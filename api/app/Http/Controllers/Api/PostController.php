<?php

namespace App\Http\Controllers\Api;

use App\Http\Controllers\Controller;
use App\Models\Festival;
use App\Models\Manifestation;
use App\Models\Session;
use App\Models\Reservation;
use App\Models\Avis;
use App\Models\User;
use App\Models\Staff;
use App\Models\Actualite;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Hash;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Laravel\Sanctum\PersonalAccessToken;
use Illuminate\Support\Str;

class PostController extends Controller
{
    /**
     * Connexion
     */
    public function connexion(Request $request)
    {
        $credentials = $request->validate([
            'email' => 'required|email',
            'password' => 'required',
        ]);

        $user = User::where('email', $credentials['email'])->first();

        if (!$user || !Hash::check($credentials['password'], $user->mdp)) {
            return response()->json([
                'message' => 'Invalid credentials',
            ], 401);
        }

        // Manually create token in calesons_api database
        $plainTextToken = Str::random(40);
        
        DB::connection('mysql')->table('personal_access_tokens')->insert([
            'tokenable_type' => User::class,
            'tokenable_id' => $user->Id_Utilisateur,
            'name' => 'auth_token',
            'token' => hash('sha256', $plainTextToken),
            'abilities' => json_encode(['*']),
            'expires_at' => null,
            'created_at' => now(),
            'updated_at' => now(),
        ]);

        return response()->json([
            'message' => 'Login successful',
            'user' => $user,
            'token' => $plainTextToken,
        ], 200);
    }

    /**
     * Connexion Staff
     */
    public function connexionStaff(Request $request)
    {
        $credentials = $request->validate([
            'email' => 'required|email',
            'password' => 'required',
        ]);

        $staff = Staff::where('email', $credentials['email'])->first();

        if (!$staff || !Hash::check($credentials['password'], $staff->mdp)) {
            return response()->json([
                'success' => false,
                'message' => 'Identifiants invalides',
            ], 401);
        }

        // Manually create token in calesons_api database
        $plainTextToken = Str::random(40);
        
        DB::connection('mysql')->table('personal_access_tokens')->insert([
            'tokenable_type' => Staff::class,
            'tokenable_id' => $staff->Id_Staff,
            'name' => 'auth_token',
            'token' => hash('sha256', $plainTextToken),
            'abilities' => json_encode(['*']),
            'expires_at' => null,
            'created_at' => now(),
            'updated_at' => now(),
        ]);

        return response()->json([
            'success' => true,
            'message' => 'Connexion réussie',
            'data' => [
                'staff' => $staff,
                'token' => $plainTextToken,
            ],
        ], 200);
    }

    /**
     * Inscription
     */
    public function inscription(Request $request)
    {
        $validated = $request->validate([
            'nom' => 'required|string|max:100',
            'prenom' => 'required|string|max:100',
            'email' => 'required|email|unique:calesons.Utilisateur,email',
            'telephone' => 'required|string|max:20',
            'mdp' => 'required|string|min:8',
        ]);

        $user = User::create([
            'nom' => $validated['nom'],
            'prenom' => $validated['prenom'],
            'email' => $validated['email'],
            'telephone' => $validated['telephone'],
            'mdp' => Hash::make($validated['mdp']),
        ]);

        // Manually create token in calesons_api database
        $plainTextToken = Str::random(40);
        
        DB::connection('mysql')->table('personal_access_tokens')->insert([
            'tokenable_type' => User::class,
            'tokenable_id' => $user->Id_Utilisateur,
            'name' => 'auth_token',
            'token' => hash('sha256', $plainTextToken),
            'abilities' => json_encode(['*']),
            'expires_at' => null,
            'created_at' => now(),
            'updated_at' => now(),
        ]);

        return response()->json([
            'message' => 'User registered successfully',
            'user' => $user,
            'token' => $plainTextToken,
        ], 201);
    }

    /**
     * Obtenir tout les festivaux
     */
    public function getAllfestival()
    {
        // <placeholder>
        $festivals = Festival::all();
        
        return response()->json([
            'message' => 'Festivals retrieved successfully',
            'data' => $festivals,
        ], 200);
    }

    /**
     * Obtenir les manifestations d'un festival avec sessions et lieux
     */
    public function getmanifestation(string $idfestival)
    {
        // Get all manifestations for this festival via Appartenir junction table
        $manifestations = Manifestation::with(['session.lieu'])
            ->whereIn('Id_Manifestation', function($query) use ($idfestival) {
                $query->select('Id_Manifestation')
                      ->from('Appartenir')
                      ->where('Id_Festival', $idfestival);
            })->get();

        if ($manifestations->isEmpty()) {
            return response()->json([
                'success' => false,
                'message' => 'Aucune manifestation trouvée pour ce festival',
            ], 404);
        }

        $data = $manifestations->map(function ($manifestation) {
            return [
                'manifestation' => $manifestation,
                'session' => $manifestation->session ? [
                    'id_session' => $manifestation->session->Id_Session,
                    'date' => $manifestation->session->date_,
                    'horaires' => [
                        'debut' => $manifestation->session->heure_debut,
                        'fin' => $manifestation->session->heure_fin,
                    ],
                    'lieu' => [
                        'id' => $manifestation->session->lieu->Id_Lieu,
                        'nom' => $manifestation->session->lieu->nom_lieu,
                        'adresse' => $manifestation->session->lieu->adresse,
                        'capacite' => $manifestation->session->lieu->capacite_max,
                        'equipements' => $manifestation->session->lieu->equipements,
                    ],
                ] : null,
            ];
        });

        return response()->json([
            'success' => true,
            'message' => 'Manifestations récupérées avec succès',
            'data' => $data,
        ], 200);
    }

    /**
     * Information d'une manifestation avec la session et le lieu
     */
    public function getdetailsmanifestation(string $idmanifestation)
    {
        $manifestation = Manifestation::with([
            'festival',
            'reservations',
            'avis',
            'session.lieu'
        ])->find($idmanifestation);

        if (!$manifestation) {
            return response()->json([
                'success' => false,
                'message' => 'Manifestation non trouvée',
            ], 404);
        }

        return response()->json([
            'success' => true,
            'message' => 'Détails de la manifestation récupérés avec succès',
            'data' => [
                'manifestation' => $manifestation,
                'session' => $manifestation->session ? [
                    'id_session' => $manifestation->session->Id_Session,
                    'date' => $manifestation->session->date_,
                    'horaires' => [
                        'debut' => $manifestation->session->heure_debut,
                        'fin' => $manifestation->session->heure_fin,
                    ],
                    'lieu' => [
                        'id' => $manifestation->session->lieu->Id_Lieu,
                        'nom' => $manifestation->session->lieu->nom_lieu,
                        'adresse' => $manifestation->session->lieu->adresse,
                        'capacite' => $manifestation->session->lieu->capacite_max,
                        'type_lieu' => $manifestation->session->lieu->type_lieu,
                        'equipements' => $manifestation->session->lieu->equipements,
                    ],
                ] : null,
            ],
        ], 200);
    }

    /**
     * Créer une réservation
     */
    public function reserver(Request $request)
    {
        $validated = $request->validate([
            'Id_Manifestation' => 'nullable|exists:calesons.Manifestation,Id_Manifestation',
            'Id_Utilisateur' => 'required|exists:calesons.Utilisateur,Id_Utilisateur',
            'id_festival' => 'nullable|integer',
            'mode_obtention' => 'required|string|in:en_ligne,sur_place',
        ]);

        $reservation = Reservation::create([
            'Id_Utilisateur' => $validated['Id_Utilisateur'],
            'Id_Manifestation' => $validated['Id_Manifestation'],
            'id_festival' => $validated['id_festival'],
            'date_reservation' => now(),
            'mode_obtention' => $validated['mode_obtention'],
            'qr_code' => uniqid('QR_'),
            'Id_Statut' => 1,
            'stripe_payment_id' => null,
        ]);

        return response()->json([
            'message' => 'Reservation created successfully',
            'data' => $reservation,
        ], 201);
    }

    /**
     *  Obtenir les réservations d'un utilisateur
     */
    public function getreservations(string $iduser)
    {
        $reservations = Reservation::where('Id_Utilisateur', $iduser)
            ->with(['manifestation', 'statut'])
            ->get();

        if ($reservations->isEmpty()) {
            return response()->json([
                'message' => 'No reservations found for this user',
            ], 404);
        }

        return response()->json([
            'message' => 'Reservations retrieved successfully',
            'data' => $reservations,
        ], 200);
    }

    /**
     * Annuler une réservation
     */
    public function annulerreservation(string $idreservation)
    {
        $reservation = Reservation::where('Id_Reservation', $idreservation)->first();

        if (!$reservation) {
            return response()->json([
                'message' => 'Reservation not found',
            ], 404);
        }

        $reservation->update(['Id_Statut' => 3]);

        return response()->json([
            'message' => 'Reservation cancelled successfully',
            'data' => $reservation,
        ], 200);
    }

    /**
     * Obtenir le profil d'un utilisateur
     */
    public function getprofil(string $iduser)
    {
        $user = User::where('Id_Utilisateur', $iduser)->with(['avis'])->first();

        if (!$user) {
            return response()->json([
                'message' => 'User not found',
            ], 404);
        }

        return response()->json([
            'message' => 'User profile retrieved successfully',
            'data' => $user,
        ], 200);
    }

    /**
     * Mettre à jour le profil d'un utilisateur
     */
    public function updateprofil(Request $request, string $iduser)
    {
        $validated = $request->validate([
            'nom' => 'sometimes|string|max:100',
            'prenom' => 'sometimes|string|max:100',
            'email' => 'sometimes|email|unique:calesons.Utilisateur,email,' . $iduser . ',Id_Utilisateur',
            'telephone' => 'sometimes|string|max:20',
            'mdp' => 'sometimes|string|min:8',
        ]);

        $user = User::where('Id_Utilisateur', $iduser)->first();

        if (!$user) {
            return response()->json([
                'message' => 'User not found',
            ], 404);
        }

        if (isset($validated['mdp'])) {
            $validated['mdp'] = Hash::make($validated['mdp']);
        }

        $user->update($validated);

        return response()->json([
            'message' => 'User profile updated successfully',
            'data' => $user,
        ], 200);
    }

    /**
     * Obtenir le QR code d'une réservation
     */
    public function getQrCode(string $idreservation)
    {
        // <placeholder>
        $reservation = Reservation::find($idreservation);

        if (!$reservation) {
            return response()->json([
                'message' => 'Reservation not found',
            ], 404);
        }

        return response()->json([
            'message' => 'QR code retrieved successfully',
            'qr_code' => $reservation->qr_code,
            'data' => $reservation,
        ], 200);
    }

    /**
     * Poster un commentaire
     */
    public function postCommentaire(Request $request)
    {
        $validated = $request->validate([
            'Id_Manifestation' => 'required|exists:calesons.Manifestation,Id_Manifestation',
            'Id_Utilisateur' => 'required|exists:calesons.Utilisateur,Id_Utilisateur',
            'comm' => 'required|string',
            'note' => 'sometimes|integer|min:1|max:5',
        ]);

        $comment = Avis::create([
            'Id_Utilisateur' => $validated['Id_Utilisateur'],
            'Id_Manifestation' => $validated['Id_Manifestation'],
            'comm' => $validated['comm'],
            'note' => $validated['note'] ?? null,
            'date_creation' => now(),
        ]);

        return response()->json([
            'message' => 'Comment posted successfully',
            'data' => $comment,
        ], 201);
    }

    /**
     * Obtenir tout les commentaires d'une manifestation
     */
    public function getCommentaires(string $idmanifestation)
    {
        $comments = Avis::where('Id_Manifestation', $idmanifestation)
            ->with('utilisateur')
            ->get();

        if ($comments->isEmpty()) {
            return response()->json([
                'message' => 'No comments found for this manifestation',
            ], 404);
        }

        return response()->json([
            'message' => 'Comments retrieved successfully',
            'data' => $comments,
        ], 200);
    }

    /**
     * Suppression de compte (RGPD mon ami)
     */
    public function supprimerCompte(Request $request)
    {
        $validated = $request->validate([
            'Id_Utilisateur' => 'required|exists:calesons.Utilisateur,Id_Utilisateur',
            'mdp' => 'required',
        ]);

        $user = User::where('Id_Utilisateur', $validated['Id_Utilisateur'])->first();

        if (!$user) {
            return response()->json([
                'message' => 'User not found',
            ], 404);
        }

        // Verify password before deletion
        if (!Hash::check($validated['mdp'], $user->mdp)) {
            return response()->json([
                'message' => 'Invalid password',
            ], 401);
        }

        // Delete user account and related data
        $user->delete();

        return response()->json([
            'message' => 'Account deleted successfully',
        ], 200);
    }

    /**
     * Obtenir les privilèges admins instantanément
     */
    public function getAdminPriv()
    {
        // On demande à la DB les privilèges admins
        try {
            $response = Storage::disk('local')->get('admin_response.txt');
            
            return response()->json([
                'data' => trim($response),
                'status' => 'success',
                'timestamp' => now(),
            ], 200);
        } catch (\Exception $e) {
            return response()->json([
                'error' => 'Unable to retrieve admin privileges',
            ], 500);
        }
    }

    /**
     * Obtenir les festivals d'un staff
     */
    public function getfestivalstaff(string $idstaff)
    {
        $staff = Staff::where('Id_Staff', $idstaff)->with('festivals')->first();

        if (!$staff) {
            return response()->json([
                'success' => false,
                'message' => 'Staff not found',
            ], 404);
        }

        if ($staff->festivals->isEmpty()) {
            return response()->json([
                'success' => false,
                'message' => 'No festivals found for this staff',
            ], 404);
        }

        return response()->json([
            'success' => true,
            'message' => 'Staff festivals retrieved successfully',
            'data' => $staff->festivals,
        ], 200);
    }

    /**
     * Obtenir tous les actualités
     */
    public function getAllActu()
    {
        $actualites = Actualite::with('staff')->get();

        if ($actualites->isEmpty()) {
            return response()->json([
                'success' => false,
                'message' => 'No news found',
            ], 404);
        }

        return response()->json([
            'success' => true,
            'message' => 'News retrieved successfully',
            'data' => $actualites,
        ], 200);
    }

    /**
     * Obtenir une actualité spécifique
     */
    public function getActu(string $idactu)
    {
        $actualite = Actualite::with('staff')->find($idactu);

        if (!$actualite) {
            return response()->json([
                'success' => false,
                'message' => 'News not found',
            ], 404);
        }

        return response()->json([
            'success' => true,
            'message' => 'News retrieved successfully',
            'data' => $actualite,
        ], 200);
    }

    /**
     * Test Daitaku Helios
     */
    public function DaitakuHelios()
    {
        return response()->json([
            'message' => 'WEIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIII',
            'status' => 'success',
            'timestamp' => now(),
        ], 200);
    }
}
