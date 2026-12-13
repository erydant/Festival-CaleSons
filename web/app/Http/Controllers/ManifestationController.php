<?php

namespace App\Http\Controllers;

use App\Models\Intervenant;
use App\Models\Manifestation;
use App\Models\Reservation;
use App\Models\Avi;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\Log;

class ManifestationController extends Controller
{
    public function detailManif($id)
    {
        Log::info('Accès au détail de manifestation', [
            'manifestation_id' => $id,
            'user_id' => Auth::id()
        ]);

        $manifestation = Manifestation::with(['session.lieu', 'appartenirs.festival', 'reservations', 'concert', 'conference', 'atelier', 'exposition'])->findOrFail($id);
        
        $festival = null;
        if ($manifestation->appartenirs->isNotEmpty()) {
            $festival = $manifestation->appartenirs->first()->festival;
        }

        // Calcul des places
        $maxCapacity = $manifestation->jauge_max;
        if (!$maxCapacity && $manifestation->session && $manifestation->session->lieu) {
            $maxCapacity = $manifestation->session->lieu->capacite_max;
        }

        $reserved = 0;
        if ($maxCapacity) {
            $reserved = $manifestation->reservations()
                ->where('Id_Statut', '!=', 3) // Exclure les annulés
                ->count();
        }

        // Récupération des artistes, intervenants et animateurs
        $artistes = collect();
        $intervenants = collect();
        $animateurs = collect();

        // Artistes du concert
        if ($manifestation->concert) {
            $artistes = $manifestation->concert->interpreters()
                ->with('artiste.personne')
                ->get()
                ->map(fn($interpreter) => $interpreter->artiste)
                ->unique('Id_Personne');
        }

        // Artistes de l'exposition
        if ($manifestation->exposition) {
            $artistesExpo = $manifestation->exposition->exposers()
                ->with('artiste.personne')
                ->get()
                ->map(fn($exposer) => $exposer->artiste);
            $artistes = $artistes->merge($artistesExpo)->unique('Id_Personne');
        }

        // Intervenants de la conférence
        if ($manifestation->conference) {
            $intervenants = $manifestation->conference->intervenirs()
                ->with('intervenant.personne')
                ->get()
                ->map(fn($intervenir) => $intervenir->intervenant);
        }

        // Animateurs de l'atelier
        if ($manifestation->atelier) {
            $animateurs = $manifestation->atelier->animers()
                ->with('animateur.personne')
                ->get()
                ->map(fn($animer) => $animer->animateur);
        }

        Log::info('Détail manifestation chargé avec succès', [
            'manifestation_id' => $id,
            'artistes_count' => $artistes->count(),
            'intervenants_count' => $intervenants->count(),
            'animateurs_count' => $animateurs->count(),
            'reservations_count' => $manifestation->reservations->count()
        ]);
        
        return view('detail_manifestation', [
            'manifestation' => $manifestation, 
            'festival' => $festival,
            'maxCapacity' => $maxCapacity,
            'reserved' => $reserved,
            'artistes' => $artistes,
            'intervenants' => $intervenants,
            'animateurs' => $animateurs
        ]);
    }

    public function showReservationPage($id)
    {
        Log::info('Accès à la page de réservation manifestation', [
            'manifestation_id' => $id,
            'user_id' => Auth::id()
        ]);

        $manifestation = Manifestation::findOrFail($id);
        $user = Auth::user();

        // Vérifier que la manifestation n'est pas terminée
        if ($manifestation->estTermine()) {
            Log::warning('Tentative de réservation pour manifestation terminée', [
                'manifestation_id' => $id,
                'user_id' => Auth::id()
            ]);
            return redirect()->back()->with('error', 'Cette manifestation est terminée. Les réservations ne sont plus possibles.');
        }

        // Trouver le festival associé à cette manifestation
        $appartenir = \App\Models\Appartenir::with('festival')->where('Id_Manifestation', $id)->first();
        if (!$appartenir || !$appartenir->festival) {
            Log::warning('Festival non associé à manifestation', [
                'manifestation_id' => $id,
                'user_id' => Auth::id()
            ]);
            return redirect()->back()->with('error', 'Cette manifestation n\'est associée à aucun festival.');
        }
        $festival = $appartenir->festival;
        $festivalId = $festival->Id_Festival;

        // Vérifier si l'utilisateur a une réservation pour ce festival
        $hasFestivalReservation = $user->reservations()->where('id_festival', $festivalId)->exists();
    
        if (!$hasFestivalReservation) {
            Log::warning('Tentative de réservation manifestation sans réservation festival', [
                'manifestation_id' => $id,
                'festival_id' => $festivalId,
                'user_id' => Auth::id()
            ]);
            return redirect()->route('festival.detail', ['id' => $festivalId])
                             ->with('error', 'Vous devez réserver pour le festival avant de pouvoir réserver pour cette manifestation.');
        }

        Log::info('Page de réservation manifestation affichée', [
            'manifestation_id' => $id,
            'festival_id' => $festivalId,
            'user_id' => Auth::id()
        ]);

        // Si tout est bon, afficher la page de réservation
        return view('reserver_manifestation', [
            'manifestation' => $manifestation,
            'festival' => $festival
        ]);
    }

    public function getPlaces($id)
    {
        Log::debug('Récupération des places disponibles', [
            'manifestation_id' => $id
        ]);

        $manifestation = Manifestation::with('session.lieu', 'reservations')->findOrFail($id);

        // Calcul des places
        $maxCapacity = $manifestation->jauge_max;
        if (!$maxCapacity && $manifestation->session && $manifestation->session->lieu) {
            $maxCapacity = $manifestation->session->lieu->capacite_max;
        }

        $reserved = 0;
        if ($maxCapacity) {
            // On compte toutes les réservations non annulées (statut != 3)
            $reserved = $manifestation->reservations()
                ->where('Id_Statut', '!=', 3)
                ->count();
        }

        $remaining = ($maxCapacity) ? max(0, $maxCapacity - $reserved) : null;

        Log::info('Places disponibles estimées', [
            'manifestation_id' => $id,
            'total' => $maxCapacity,
            'reserved' => $reserved,
            'remaining' => $remaining
        ]);

        return response()->json([
            'total' => $maxCapacity,
            'reserved' => $reserved,
            'remaining' => $remaining
        ]);
    }

    public function getAvis($id)
    {
        Log::debug('Récupération des avis manifestation', [
            'manifestation_id' => $id
        ]);

        $avis = Avi::with('utilisateur')
            ->where('Id_Manifestation', $id)
            ->where('statut_moderation', 4) // Afficher uniquement les avis validés
            ->orderByDesc('date_creation')
            ->get();

        Log::info('Avis manifestation récupérés', [
            'manifestation_id' => $id,
            'avis_count' => $avis->count()
        ]);

        $payload = $avis->map(function ($avi) {
            $nom = $avi->utilisateur?->nom ?? '';
            $prenom = $avi->utilisateur?->prenom ?? '';
            $auteur = trim($nom . ' ' . $prenom);

            return [
                'id' => $avi->Id_Avis,
                'note' => $avi->note ?? 0,
                'comm' => $avi->comm ?? '',
                'date' => $avi->date_creation ? $avi->date_creation->format('d/m/Y') : null,
                'auteur' => $auteur !== '' ? $auteur : 'Anonyme',
            ];
        });

        return response()->json($payload);
    }
}
