<?php

namespace App\Http\Controllers;

use App\Models\Avi;
use App\Models\Festival;
use App\Models\Manifestation;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Validator;

class AvisController extends Controller
{
    public function store(Request $request)
    {
        Log::info('Tentative de création d\'avis', [
            'user_id' => Auth::id(),
            'festival_id' => $request->festival_id,
            'manifestation_id' => $request->manifestation_id,
            'note' => $request->note
        ]);

        $validator = Validator::make($request->all(), [
            'note' => 'required|numeric|min:0|max:5',
            'comm' => 'nullable|string|max:200',
            'festival_id' => 'nullable|exists:Festival,Id_Festival',
            'manifestation_id' => 'nullable|exists:Manifestation,Id_Manifestation',
        ]);

        if ($validator->fails()) {
            Log::warning('Validation échouée pour un avis', [
                'user_id' => Auth::id(),
                'errors' => $validator->errors()->all()
            ]);
            if ($request->expectsJson()) {
                return response()->json(['message' => $validator->errors()->first()], 422);
            }
            return back()->withErrors($validator)->withInput();
        }

        // Vérification Blacklist (Insultes / Nuisances)
        $blacklist = [
            // insultes générales
            'merde', 'connard', 'connasse', 'salaud', 'salope', 'idiot', 'idiote',
            'imbecile', 'imbécile', 'cretin', 'crétin', 'debile', 'débile',
            'abruti', 'abrutie', 'con', 'conne', 'batard', 'bâtard',
            'enfoire', 'enfoiré', 'pourri', 'pourrie',

            // grossièretés
            'putain', 'pute', 'bordel', 'chiant', 'chiante', 'chier',
            'gueule', 'ta gueule', 'foutre', 'encule', 'enculé',

            // nuisance / agressivité
            'haine', 'violence', 'menace', 'menacer', 'agression', 'harcelement',
            'harcèlement', 'insulte', 'nuisance', 'provocation',

            // variantes courantes
            'fdp', 'tg', 'ntm'
        ];
        if ($request->comm) {

            $comment = mb_strtolower($request->comm);
            // Utilisation de Str::ascii pour éviter les erreurs iconv sur Windows
            $comment = \Illuminate\Support\Str::ascii($comment);

            $pattern = '/\b(' . implode('|', array_map('preg_quote', $blacklist)) . ')\b/u';

            if (preg_match($pattern, $comment)) {
                Log::warning('Avis rejeté : termes inappropriés détectés', [
                    'user_id' => Auth::id(),
                    'manifestation_id' => $request->manifestation_id,
                    'festival_id' => $request->festival_id
                ]);

                if ($request->expectsJson()) {
                    return response()->json([
                        'message' => 'Votre avis contient des termes inappropriés et ne peut pas être publié.'
                    ], 422);
                }

                return back()
                    ->withErrors(['comm' => 'Votre avis contient des termes inappropriés.'])
                    ->withInput();
            }
        }

        $avis = new Avi();
        $avis->note = $request->note;
        $avis->comm = $request->comm;
        $avis->date_creation = now();
        $avis->Id_Utilisateur = Auth::id();
        $avis->statut_moderation = 2; // En attente de modération ? Ou publié direct ?

        if ($request->has('festival_id') && $request->festival_id) {
            $festival = Festival::find($request->festival_id);
            if (!$festival || !$festival->estTermine()) {
                Log::warning('Avis festival rejeté : festival non terminé', [
                    'user_id' => Auth::id(),
                    'festival_id' => $request->festival_id
                ]);
                 if ($request->expectsJson()) {
                     return response()->json(['message' => 'Le festival n\'est pas terminé.'], 422);
                 }
                 return back()->withErrors(['error' => 'Le festival n\'est pas terminé.']);
            }
            if (Avi::where('Id_Utilisateur', Auth::id())->where('Id_Festival', $request->festival_id)->exists()) {
                Log::info('Avis festival rejeté : avis en double', [
                    'user_id' => Auth::id(),
                    'festival_id' => $request->festival_id
                ]);
                if ($request->expectsJson()) {
                     return response()->json(['message' => 'Vous avez déjà donné votre avis sur ce festival.'], 422);
                }
                return back()->withErrors(['error' => 'Vous avez déjà donné votre avis sur ce festival.']);
            }

            $avis->Id_Festival = $request->festival_id;
        } elseif ($request->has('manifestation_id') && $request->manifestation_id) {
            $manifestation = Manifestation::find($request->manifestation_id);
             if (!$manifestation || !$manifestation->estTermine()) {
                Log::warning('Avis manifestation rejeté : manifestation non terminée', [
                    'user_id' => Auth::id(),
                    'manifestation_id' => $request->manifestation_id
                ]);
                 if ($request->expectsJson()) {
                     return response()->json(['message' => 'La manifestation n\'est pas terminée.'], 422);
                 }
                 return back()->withErrors(['error' => 'La manifestation n\'est pas terminée.']);
            }

            if (Avi::where('Id_Utilisateur', Auth::id())->where('Id_Manifestation', $request->manifestation_id)->exists()) {
                Log::info('Avis manifestation rejeté : avis en double', [
                    'user_id' => Auth::id(),
                    'manifestation_id' => $request->manifestation_id
                ]);
                if ($request->expectsJson()) {
                     return response()->json(['message' => 'Vous avez déjà donné votre avis sur cette manifestation.'], 422);
                }
                return back()->withErrors(['error' => 'Vous avez déjà donné votre avis sur cette manifestation.']);
            }

            $avis->Id_Manifestation = $request->manifestation_id;
        } else {
             Log::warning('Avis rejeté : aucune cible spécifiée', [
                 'user_id' => Auth::id()
             ]);
             if ($request->expectsJson()) {
                 return response()->json(['message' => 'Aucune cible spécifiée.'], 422);
             }
             return back()->withErrors(['error' => 'Aucune cible spécifiée.']);
        }

        $avis->save();

        Log::info('Avis créé avec succès', [
            'avis_id' => $avis->Id_Avis,
            'user_id' => Auth::id(),
            'festival_id' => $avis->Id_Festival,
            'manifestation_id' => $avis->Id_Manifestation,
            'note' => $avis->note
        ]);

        if ($request->expectsJson()) {
            return response()->json([
                'message' => 'Votre avis est en attente de modération.',
                'avis' => [
                    'nom_utilisateur' => Auth::user()->nom ?? Auth::user()->name ?? 'Anonyme',
                    'date' => $avis->date_creation->format('d/m/Y'),
                    'note' => $avis->note,
                    'comm' => $avis->comm
                ]
            ], 201);
        }

        return back()->with('success', 'Votre avis est en attente de modération.');
    }
}
