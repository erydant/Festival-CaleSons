<?php

namespace App\Http\Controllers;

use App\Models\Reservation;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\Log;
use Barryvdh\DomPDF\Facade\Pdf;

class ReservationController extends Controller
{
    public function downloadTicket($id)
    {
        Log::info('Téléchargement de ticket', [
            'reservation_id' => $id,
            'user_id' => Auth::id()
        ]);

        $reservation = Reservation::with(['festival', 'manifestation', 'manifestation.session', 'manifestation.session.lieu'])->findOrFail($id);

        if ($reservation->Id_Statut == 3) {
            Log::warning('Tentative de téléchargement de ticket annulé', [
                'reservation_id' => $id,
                'user_id' => Auth::id()
            ]);
            return view('errors.ticket_cancelled', ['reservation' => $reservation]);
        }
        
        if (Auth::id() !== $reservation->Id_Utilisateur) {
            Log::warning('Accès non autorisé au ticket', [
                'reservation_id' => $id,
                'user_id' => Auth::id(),
                'owner_id' => $reservation->Id_Utilisateur
            ]);
            abort(403);
        }

        $user = Auth::user();
        $type = $reservation->id_festival ? 'festival' : 'manifestation';
        $event = $type === 'festival' ? $reservation->festival : $reservation->manifestation;

        $hasGd = extension_loaded('gd');

        $pdf = Pdf::loadView('emails.reservation_ticket_pdf', [
            'reservations' => [$reservation],
            'event' => $event,
            'user' => $user,
            'type' => $type,
            'hasGd' => $hasGd
        ]);
        

        $pdf->setOption(['isRemoteEnabled' => true]);

        $filename = 'ticket_' . \Illuminate\Support\Str::slug($user->nom) . '_' . \Illuminate\Support\Str::slug($user->prenom) . '_' . $reservation->Id_Reservation . '.pdf';

        Log::info('Ticket PDf généré avec succès', [
            'reservation_id' => $id,
            'user_id' => Auth::id(),
            'type' => $type
        ]);

        return $pdf->download($filename);
    }

    public function showTickets($id, $type = 'festival')
    {
        Log::info('Affichage des tickets', [
            'event_id' => $id,
            'type' => $type,
            'user_id' => Auth::id()
        ]);

        $user = Auth::user();

        if ($type == 'festival') {
            $reservations = Reservation::where('Id_Utilisateur', $user->Id_Utilisateur)
                ->where('id_festival', $id)
                ->with(['festival'])
                ->get();
            
            $event = $reservations->first()->festival;
        } else {
            $reservations = Reservation::where('Id_Utilisateur', $user->Id_Utilisateur)
                ->where('Id_Manifestation', $id)
                ->with(['manifestation', 'manifestation.session'])
                ->get();

            $event = $reservations->first()->manifestation;
        }

        if ($reservations->isEmpty()) {
            Log::warning('Aucune réservation trouvée', [
                'event_id' => $id,
                'type' => $type,
                'user_id' => Auth::id()
            ]);
            return redirect()->route('dashboard')->with('error', 'Aucune réservation trouvée.');
        }

        // Limiter les réservations de manifestations aux manifestations liées
        // soit au festival affiché, soit à la manifestation demandée
        if ($type == 'festival') {
            // récupérer les Id_Manifestation appartenant au festival
            $manifestationIds = \App\Models\Appartenir::where('Id_Festival', $id)->pluck('Id_Manifestation')->toArray();

            $manifestationReservations = Reservation::where('Id_Utilisateur', $user->Id_Utilisateur)
                ->whereIn('Id_Manifestation', $manifestationIds)
                ->with(['manifestation', 'manifestation.session', 'manifestation.session.lieu'])
                ->get()
                ->groupBy('Id_Manifestation');
        } else {
            $manifestationReservations = Reservation::where('Id_Utilisateur', $user->Id_Utilisateur)
                ->where('Id_Manifestation', $id)
                ->with(['manifestation', 'manifestation.session', 'manifestation.session.lieu'])
                ->get()
                ->groupBy('Id_Manifestation');
        }

        Log::info('Tickets affichés avec succès', [
            'event_id' => $id,
            'type' => $type,
            'reservations_count' => $reservations->count()
        ]);

        return view('my_tickets', [
            'reservations' => $reservations,
            'event' => $event,
            'type' => $type,
            'manifestationReservations' => $manifestationReservations
        ]);
    }

    /**
     * Afficher le formulaire de validation avec PIN
     */
    public function validateTicket($uuid)
    {
        Log::debug('Accès à la validation de ticket', [
            'uuid' => $uuid
        ]);

        // Rechercher la réservation par UUID au lieu de l'ID
        $reservation = Reservation::where('qr_code', $uuid)->first();
        
        if (!$reservation) {
            Log::warning('Ticket invalide', [
                'uuid' => $uuid
            ]);
            return view('errors.ticket_invalid');
        }

        if ($reservation->Id_Statut == 3) {
            Log::info('Ticket annulé', [
                'uuid' => $uuid,
                'reservation_id' => $reservation->Id_Reservation
            ]);
            return view('errors.ticket_cancelled', ['reservation' => $reservation, 'uuid' => $uuid]);
        }
        
        return view('staff.validate_pin', ['uuid' => $uuid, 'reservation' => $reservation]);
    }

    /**
     * Traiter la validation du ticket avec le mot de passe
     */
    public function processValidation(Request $request, $uuid)
    {
        Log::info('Tentative de validation ticket', [
            'uuid' => $uuid
        ]);

        $ADMIN_PASSWORD = env('SCANNER_ADMIN_PASSWORD');

        if ($request->input('password') !== $ADMIN_PASSWORD) {
            Log::warning('Mot de passe incorrect pour validation ticket', [
                'uuid' => $uuid
            ]);
            return back()->with('error', 'Mot de passe incorrect');
        }

        // Rechercher par UUID
        $reservation = Reservation::with('utilisateur')->where('qr_code', $uuid)->first();
        
        if (!$reservation) {
            Log::warning('Ticket invalide lors de validation', [
                'uuid' => $uuid
            ]);
            return view('errors.ticket_invalid');
        }

        if ($reservation->Id_Statut == 3) {
            Log::warning('Ticket annulé lors de validation', [
                'uuid' => $uuid,
                'reservation_id' => $reservation->Id_Reservation
            ]);
            return view('errors.ticket_cancelled', ['reservation' => $reservation, 'uuid' => $uuid]);
        }

        if ($reservation->date_utilisation) {
            Log::warning('Ticket déjà utilisé', [
                'uuid' => $uuid,
                'reservation_id' => $reservation->Id_Reservation
            ]);
            return view('errors.ticket_used', ['reservation' => $reservation, 'uuid' => $uuid]);
        }

        $reservation->date_utilisation = now();
        $reservation->Id_Statut = 6; // Statut "Utilisé"
        $reservation->save();

        Log::info('Ticket validé avec succès', [
            'uuid' => $uuid,
            'reservation_id' => $reservation->Id_Reservation,
            'user_id' => $reservation->utilisateur->Id_Utilisateur
        ]);

        return view('staff.validate_success', ['reservation' => $reservation, 'uuid' => $uuid]);
    }
}