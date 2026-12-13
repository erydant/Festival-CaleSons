<?php

namespace App\Http\Controllers;

use App\Models\Festival;
use App\Models\Manifestation;
use App\Models\Partenariat;
use App\Models\Sponsor;
use App\Models\Sponsoriser;
use App\Models\Avi;
use App\Models\Appartenir;
use Carbon\Carbon;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Auth;

class FestivalController extends Controller
{
     function list(){
        Log::info('Accès à la liste des festivals', [
            'user_id' => Auth::id()
        ]);
        return view("festivals-list", ["festivals" => Festival::all()]);
    }
    
    function detail($id){
        Log::info('Accès au détail festival', [
            'festival_id' => $id,
            'user_id' => Auth::id()
        ]);

        $festival = Festival::find($id);

        if (!$festival) {
            Log::warning('Festival non trouvé', [
                'festival_id' => $id
            ]);
            abort(404);
        }

        // Récupérer les manifestations via la table Appartenir
        $manifestationIds = \App\Models\Appartenir::where('Id_Festival', $id)->pluck('Id_Manifestation');
        $manifestations = Manifestation::with('session.lieu')->whereIn('Id_Manifestation', $manifestationIds)->get();
        $festival->manifestations = $manifestations;

        // Récupérer les sponsors via la table Partenariat
        $sponsorIds = Partenariat::where('Id_Festival', $id)->pluck('Id_Sponsor');
        $sponsors = Sponsor::whereIn('Id_Sponsor', $sponsorIds)->get();
        $festival->sponsors = $sponsors;

        Log::info('Détail festival chargé', [
            'festival_id' => $id,
            'manifestations_count' => $manifestations->count(),
            'sponsors_count' => $sponsors->count()
        ]);
        
        return view("detail_festival", ["festival" => $festival]);
    }

    public function planning($id)
    {
        Log::info('Accès au planning festival', [
            'festival_id' => $id,
            'user_id' => Auth::id()
        ]);

        $festival = Festival::findOrFail($id);

        $manifestationIds = Appartenir::where('Id_Festival', $id)->pluck('Id_Manifestation');
        $manifestations = Manifestation::with(['session.lieu', 'concert', 'atelier', 'conference', 'exposition'])
            ->whereIn('Id_Manifestation', $manifestationIds)
            ->get();

        $planning = [];
        $tba = collect();

        foreach ($manifestations as $manifestation) {
            $session = $manifestation->session;
            if (!$session || !$session->date_) {
                $tba->push($manifestation);
                continue;
            }

            $dateKey = $session->date_->format('Y-m-d');
            if (!isset($planning[$dateKey])) {
                $planning[$dateKey] = [];
            }
            $planning[$dateKey][] = $manifestation;
        }

        $days = [];
        if ($festival->date_debut && $festival->date_fin) {
            $current = $festival->date_debut->copy()->startOfDay();
            $end = $festival->date_fin->copy()->startOfDay();
            while ($current <= $end) {
                $days[] = $current->copy();
                $current->addDay();
            }
        } else {
            $dateKeys = array_keys($planning);
            sort($dateKeys);
            foreach ($dateKeys as $dateKey) {
                $days[] = Carbon::createFromFormat('Y-m-d', $dateKey);
            }
        }

        $hours = range(8, 22);
        $grid = [];

        foreach ($planning as $dateKey => $manifs) {
            foreach ($manifs as $manifestation) {
                $hour = $manifestation->session?->heure_debut?->format('H');
                $hourInt = $hour !== null ? (int) $hour : null;
                if ($hourInt === null) {
                    $tba->push($manifestation);
                    continue;
                }

                if (!isset($grid[$dateKey])) {
                    $grid[$dateKey] = [];
                }
                if (!isset($grid[$dateKey][$hourInt])) {
                    $grid[$dateKey][$hourInt] = [];
                }
                $grid[$dateKey][$hourInt][] = $manifestation;
            }
        }

        Log::info('Planning festival chargé', [
            'festival_id' => $id,
            'manifestations_count' => count($planning),
            'tba_count' => $tba->count()
        ]);

        return view('planning_festival', [
            'festival' => $festival,
            'days' => $days,
            'hours' => $hours,
            'grid' => $grid,
            'tba' => $tba
        ]);
    }

    public function getAvis($id)
    {
        Log::debug('Récupération des avis festival', [
            'festival_id' => $id
        ]);

        $avis = Avi::with('utilisateur')
            ->where('Id_Festival', $id)
            ->where('statut_moderation', 4) // Afficher uniquement les avis validés
            ->orderByDesc('date_creation')
            ->get();

        Log::info('Avis festival récupérés', [
            'festival_id' => $id,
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

    public function reserver($id)
    {
        Log::info('Accès à la page de réservation festival', [
            'festival_id' => $id,
            'user_id' => Auth::id()
        ]);

        $festival = Festival::findOrFail($id);

        // Vérifier que le festival n'est pas terminé
        if ($festival->estTermine()) {
            Log::warning('Tentative de réservation pour festival terminé', [
                'festival_id' => $id,
                'user_id' => Auth::id()
            ]);
            return back()->with('error', 'Ce festival est terminé. Les réservations ne sont plus possibles.');
        }

        // Calcul des tarifs
        $pleinTarif = $festival->prix;
        $tarifEtudiant = $pleinTarif * 0.80; // -20%
        $tarifEnfant = $pleinTarif * 0.70; // -30%

        $tarifs = [
            ['libelle' => 'Plein tarif', 'prix' => $pleinTarif],
            ['libelle' => 'Étudiant', 'prix' => $tarifEtudiant],
            ['libelle' => 'Moins de 10 ans', 'prix' => $tarifEnfant],
        ];

        return view('reserver_festival', [
            'festival' => $festival,
            'tarifs' => $tarifs
        ]);
    }

    public function validateSponsorCode(Request $request, $id)
    {
        $code = trim((string) $request->input('code', ''));

        Log::info('Validation code sponsor', [
            'festival_id' => $id,
            'user_id' => Auth::id()
        ]);

        if ($code === '') {
            Log::warning('Code sponsor manquant', [
                'festival_id' => $id,
                'user_id' => Auth::id()
            ]);
            return response()->json([
                'valid' => false,
                'message' => 'Code sponsor manquant.'
            ], 422);
        }

        $sponsoriser = Sponsoriser::where('Id_Festival', $id)
            ->where('code_sponsor', $code)
            ->first();

        if (!$sponsoriser) {
            Log::warning('Code sponsor invalide', [
                'festival_id' => $id,
                'user_id' => Auth::id()
            ]);
            return response()->json([
                'valid' => false,
                'message' => 'Code sponsor invalide.'
            ], 404);
        }

        if ($sponsoriser->date_utilisation) {
            Log::warning('Code sponsor déjà utilisé', [
                'festival_id' => $id,
                'user_id' => Auth::id()
            ]);
            return response()->json([
                'valid' => false,
                'message' => 'Ce code sponsor a déjà été utilisé.'
            ], 409);
        }

        Log::info('Code sponsor validé avec succès', [
            'festival_id' => $id,
            'user_id' => Auth::id()
        ]);

        return response()->json([
            'valid' => true,
            'message' => 'Code sponsor valide.'
        ]);
    }

}
