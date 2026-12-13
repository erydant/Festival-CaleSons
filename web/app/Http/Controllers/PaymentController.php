<?php

namespace App\Http\Controllers;

use App\Models\Festival;
use App\Models\Manifestation;
use App\Models\Reservation;
use App\Models\Sponsoriser;
use App\Mail\ReservationTicket;
use App\Mail\ReservationCancelled;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\DB;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Str;
use Stripe\Stripe;
use Stripe\Refund;
use Stripe\Checkout\Session;
use Carbon\Carbon;

class PaymentController extends Controller
{
    /**
     * Paiement pour un festival (avec montant réel)
     */
    public function checkoutFestival(Request $request, $id)
    {
        Log::info('Accès au checkout festival', [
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
            return redirect()->back()->with('error', 'Ce festival est terminé. Les réservations ne sont plus possibles.');
        }
        
        $user = Auth::user();

        // Récupération des quantités sélectionnées
        $quantities = $request->input('quantities', []);

        // Code sponsor (offre une place)
        $sponsorCode = trim((string) $request->input('sponsor_code', ''));
        $qtySponsor = min(1, (int) ($quantities['sponsor'] ?? 0));

        if ($qtySponsor > 0) {
            if ($sponsorCode === '') {
                Log::warning('Code sponsor manquant', [
                    'festival_id' => $id,
                    'user_id' => Auth::id()
                ]);
                return redirect()->back()->with('error', 'Veuillez saisir un code sponsor pour la place offerte.');
            }

            $sponsoriser = Sponsoriser::where('Id_Festival', $id)
                ->where('code_sponsor', $sponsorCode)
                ->first();

            if (!$sponsoriser) {
                Log::warning('Code sponsor invalide', [
                    'festival_id' => $id,
                    'user_id' => Auth::id()
                ]);
                return redirect()->back()->with('error', 'Code sponsor invalide.');
            }

            if ($sponsoriser->date_utilisation) {
                Log::warning('Code sponsor déjà utilisé', [
                    'festival_id' => $id,
                    'user_id' => Auth::id()
                ]);
                return redirect()->back()->with('error', 'Ce code sponsor a déjà été utilisé.');
            }
        }
        
        Stripe::setApiKey(config('services.stripe.secret'));

        // Calcul des tarifs
        $pleinTarif = $festival->prix;
        $tarifEtudiant = $pleinTarif * 0.80;
        $tarifEnfant = $pleinTarif * 0.70;

        $lineItems = [];
        $totalAmount = 0;
        $totalTickets = 0;

        // Configuration des tarifs avec leurs détails
        $tarifs = [
            'plein' => [
                'label' => 'Plein tarif',
                'prix' => $pleinTarif,
                'description' => 'Accès complet au festival'
            ],
            'etudiant' => [
                'label' => 'Tarif étudiant (-20%)',
                'prix' => $tarifEtudiant,
                'description' => 'Sur présentation de la carte étudiante'
            ],
            'enfant' => [
                'label' => 'Tarif moins de 10 ans (-30%)',
                'prix' => $tarifEnfant,
                'description' => 'Pour les enfants de moins de 10 ans'
            ],
        ];

        // Génération des line items
        foreach ($tarifs as $type => $tarif) {
            if (isset($quantities[$type]) && $quantities[$type] > 0) {
                $quantity = (int)$quantities[$type];
                
                $lineItems[] = [
                    'price_data' => [
                        'currency' => 'eur',
                        'product_data' => [
                            'name' => $festival->theme . ' - ' . $tarif['label'],
                            'description' => $tarif['description'],
                            'images' => [
                                url('storage/' . $festival->image)
                            ],
                        ],
                        'unit_amount' => (int)($tarif['prix'] * 100),
                    ],
                    'quantity' => $quantity,
                ];
                
                $totalAmount += $tarif['prix'] * $quantity;
                $totalTickets += $quantity;
            }
        }

        // Validation
        if (empty($lineItems) && $qtySponsor === 0) {
            return redirect()->back()->with('error', 'Veuillez sélectionner au moins un billet.');
        }

        Stripe::setApiKey(config('services.stripe.secret'));

        try {
            $sessionParams = [
                'payment_method_types' => ['card'],
                
                'success_url' => route('payment.success') . '?session_id={CHECKOUT_SESSION_ID}&type=festival&id=' . $id,
                'cancel_url' => route('payment.cancel') . '?festival_id=' . $id,
                
                'client_reference_id' => $user->Id_Utilisateur . '_festival_' . $id . '_' . time(),
                
                'locale' => 'fr',
                
                'customer_email' => $user->email,
                
                'expires_at' => now()->addMinutes(30)->timestamp,
                
                'metadata' => [
                    'user_id' => $user->Id_Utilisateur,
                    'user_name' => $user->name,
                    'user_email' => $user->email,
                    
                    'festival_id' => $id,
                    'festival_name' => $festival->theme,
                    'festival_date' => $festival->annee->format('Y-m-d'),
                    
                    'qty_plein' => $quantities['plein'] ?? 0,
                    'qty_etudiant' => $quantities['etudiant'] ?? 0,
                    'qty_enfant' => $quantities['enfant'] ?? 0,
                    'qty_sponsor' => $qtySponsor,
                    'total_tickets' => $totalTickets + $qtySponsor,
                    'total_amount' => number_format($totalAmount, 2, '.', ''),
                    
                    'order_date' => now()->toDateTimeString(),
                    'order_type' => 'festival',
                    'sponsor_code' => $sponsorCode,
                ],
                
            ];

            if ($totalAmount > 0) {
                $sessionParams['mode'] = 'payment';
                $sessionParams['line_items'] = $lineItems;
                $sessionParams['submit_type'] = 'pay';
                $sessionParams['custom_text'] = [
                    'submit' => [
                        'message' => 'Vos billets seront envoyés par email après le paiement.',
                    ],
                ];
            } else {
                // Mode setup pour sponsor uniquement (montant = 0€)
                // Stripe n'accepte pas line_items en setup mode
                $sessionParams['mode'] = 'setup';
            }

            $session = Session::create($sessionParams);

            Log::info('Session Stripe créée pour festival', [
                'festival_id' => $id,
                'user_id' => Auth::id(),
                'session_id' => $session->id,
                'total_amount' => $totalAmount,
                'total_tickets' => $totalTickets + $qtySponsor
            ]);

            return redirect($session->url);
            
        } catch (\Stripe\Exception\CardException $e) {
            Log::error('Stripe Card Error: ' . $e->getMessage(), [
                'festival_id' => $id,
                'user_id' => Auth::id()
            ]);
            return redirect()->back()->with('error', 'Erreur de carte bancaire : ' . $e->getError()->message);
        } catch (\Stripe\Exception\InvalidRequestException $e) {
            Log::error('Stripe Invalid Request: ' . $e->getMessage(), [
                'festival_id' => $id,
                'user_id' => Auth::id()
            ]);
            return redirect()->back()->with('error', 'Une erreur technique est survenue. Veuillez réessayer.');
        } catch (\Stripe\Exception\AuthenticationException $e) {
            Log::error('Stripe Authentication Error: ' . $e->getMessage(), [
                'festival_id' => $id,
                'user_id' => Auth::id()
            ]);
            return redirect()->back()->with('error', 'Une erreur d\'authentification est survenue. Veuillez réessayer.');
        } catch (\Exception $e) {
            Log::error('Stripe General Error: ' . $e->getMessage(), [
                'festival_id' => $id,
                'user_id' => Auth::id()
            ]);
            return redirect()->back()->with('error', 'Une erreur est survenue lors du paiement.');
        }
    }

    /**
     * Paiement pour une manifestation (payante ou gratuite)
     */
    public function checkoutManifestation(Request $request, $id)
    {
        Log::info('Accès au checkout manifestation', [
            'manifestation_id' => $id,
            'user_id' => Auth::id()
        ]);

        $manifestation = Manifestation::findOrFail($id);
        
        // Vérifier que la manifestation n'est pas terminée
        if ($manifestation->estTermine()) {
            Log::warning('Tentative de réservation pour manifestation terminée', [
                'manifestation_id' => $id,
                'user_id' => Auth::id()
            ]);
            return redirect()->back()->with('error', 'Cette manifestation est terminée. Les réservations ne sont plus possibles.');
        }
        
        $user = Auth::user();
        $quantity = (int)$request->input('quantity', 1);

        Stripe::setApiKey(config('services.stripe.secret'));

        try {
            if ($quantity < 1) {
                Log::warning('Quantité invalide pour manifestation', [
                    'manifestation_id' => $id,
                    'quantity' => $quantity,
                    'user_id' => Auth::id()
                ]);
                return redirect()->back()->with('error', 'La quantité doit être supérieure à 0.');
            }

            $sessionParams = [
                'payment_method_types' => ['card'],
                'success_url' => route('payment.success') . '?session_id={CHECKOUT_SESSION_ID}&type=manifestation&id=' . $id . '&quantity=' . $quantity,
                'cancel_url' => route('payment.cancel'),
                'client_reference_id' => $user->Id_Utilisateur . '_manifestation_' . $id,
                'customer_email' => $user->email,
                'metadata' => [
                    'user_id' => $user->Id_Utilisateur,
                    'manifestation_id' => $id,
                    'quantity' => $quantity,
                ],
            ];

            if ($manifestation->est_payante && $manifestation->prix > 0) {
                $sessionParams['mode'] = 'payment';
                $sessionParams['line_items'] = [[
                    'price_data' => [
                        'currency' => 'eur',
                        'product_data' => [
                            'name' => $manifestation->titre ?? 'Manifestation',
                            'description' => $manifestation->resume ? substr($manifestation->resume, 0, 500) : null,
                        ],
                        'unit_amount' => (int)(($manifestation->prix ?? 0) * 100),
                    ],
                    'quantity' => $quantity,
                ]];
            } else {
                $sessionParams['mode'] = 'setup';
            }

            $session = Session::create($sessionParams);

            Log::info('Session Stripe créée pour manifestation', [
                'manifestation_id' => $id,
                'user_id' => Auth::id(),
                'session_id' => $session->id,
                'quantity' => $quantity
            ]);

            return redirect($session->url);
        } catch (\Exception $e) {
            Log::error('Stripe Manifestation Session Error: ' . $e->getMessage(), [
                'manifestation_id' => $id,
                'user_id' => Auth::id()
            ]);
            return redirect()->back()->with('error', 'Une erreur est survenue lors de l\'initialisation du paiement.');
        }
    }

    /**
     * Page de succès après paiement
     */
    public function success(Request $request)
    {
        $sessionId = $request->get('session_id');
        $type = $request->get('type');
        $id = $request->get('id');

        Log::info('Accès à la page de succès paiement', [
            'session_id' => $sessionId,
            'type' => $type,
            'event_id' => $id,
            'user_id' => Auth::id()
        ]);

        if (!$sessionId) {
            Log::warning('Session invalide dans success', [
                'user_id' => Auth::id()
            ]);
            return redirect()->route('dashboard')->with('error', 'Session invalide.');
        }

        Stripe::setApiKey(config('services.stripe.secret'));

        try {
            $session = Session::retrieve($sessionId);

            $paymentIntentId = null;

            if ($session->mode === 'setup') {
                $paymentIntentId = $session->setup_intent ?? $session->id;
            } else {
                if ($session->payment_status !== 'paid') {
                    return redirect()->route('dashboard')->with('error', 'Paiement non validé.');
                }
                $paymentIntentId = $session->payment_intent;
            }

            // Use a transaction to ensure database consistency
            return DB::transaction(function () use ($session, $paymentIntentId, $sessionId, $type, $id, $request) {
                // Check if reservations already exist within the transaction to avoid race conditions
                // Note: Ideally we would lock updates, but for inserts we just check existence.
                $existingReservations = Reservation::where('stripe_payment_id', $paymentIntentId)->exists();
                
                if ($existingReservations) {
                     return redirect()->route('tickets.show', ['id' => $id, 'type' => $type])
                                      ->with('success', 'Paiement validé. Vos billets sont disponibles.');
                }

                $user = Auth::user();

                if ($type === 'festival') {
                    $festival = Festival::findOrFail($id);
                    $metadata = $session->metadata;
                    
                    $qtyPlein = (int)($metadata->qty_plein ?? 0);
                    $qtyEtudiant = (int)($metadata->qty_etudiant ?? 0);
                    $qtyEnfant = (int)($metadata->qty_enfant ?? 0);
                    
                    $pleinTarif = $festival->prix;
                    $tarifEtudiant = $pleinTarif * 0.80;
                    $tarifEnfant = $pleinTarif * 0.70;
                    
                    $reservationsCreated = [];

                    // Créer une réservation par billet PLEIN TARIF
                    for ($i = 0; $i < $qtyPlein; $i++) {
                        // Générer un UUID unique pour le QR code
                        $qrUuid = Str::uuid()->toString();
                        
                        $reservation = Reservation::create([
                            'Id_Utilisateur' => $user->Id_Utilisateur,
                            'id_festival' => $id,
                            'Id_Manifestation' => null,
                            'date_reservation' => now(),
                            'Id_Statut' => 2,
                            'mode_obtention' => 'en_ligne',
                            'prix_payer' => $pleinTarif,
                            'qr_code' => $qrUuid, 
                            'stripe_payment_id' => $paymentIntentId,
                        ]);
                        
                        $reservationsCreated[] = [
                            'reservation' => $reservation,
                            'type' => 'Plein tarif',
                            'prix' => $pleinTarif
                        ];
                    }

                    // Créer une réservation par billet ÉTUDIANT
                    for ($i = 0; $i < $qtyEtudiant; $i++) {
                        $qrUuid = Str::uuid()->toString();
                        
                        $reservation = Reservation::create([
                            'Id_Utilisateur' => $user->Id_Utilisateur,
                            'id_festival' => $id,
                            'Id_Manifestation' => null,
                            'date_reservation' => now(),
                            'Id_Statut' => 2,
                            'mode_obtention' => 'en_ligne',
                            'prix_payer' => $tarifEtudiant,
                            'qr_code' => $qrUuid,
                            'stripe_payment_id' => $paymentIntentId,
                        ]);
                        
                        $reservationsCreated[] = [
                            'reservation' => $reservation,
                            'type' => 'Tarif étudiant',
                            'prix' => $tarifEtudiant
                        ];
                    }

                    // Créer une réservation par billet ENFANT
                    for ($i = 0; $i < $qtyEnfant; $i++) {
                        $qrUuid = Str::uuid()->toString();
                        
                        $reservation = Reservation::create([
                            'Id_Utilisateur' => $user->Id_Utilisateur,
                            'id_festival' => $id,
                            'Id_Manifestation' => null,
                            'date_reservation' => now(),
                            'Id_Statut' => 2,
                            'mode_obtention' => 'en_ligne',
                            'prix_payer' => $tarifEnfant,
                            'qr_code' => $qrUuid,
                            'stripe_payment_id' => $paymentIntentId,
                        ]);

                        $reservationsCreated[] = [
                            'reservation' => $reservation,
                            'type' => 'Tarif enfant',
                            'prix' => $tarifEnfant
                        ];
                    }

                    // Appliquer le code sponsor (place offerte)
                    $sponsorCode = $metadata->sponsor_code ?? null;
                    $qtySponsor = (int) ($metadata->qty_sponsor ?? 0);
                    if ($sponsorCode && $qtySponsor > 0) {
                        $sponsoriser = Sponsoriser::where('Id_Festival', $id)
                            ->where('code_sponsor', $sponsorCode)
                            ->first();

                        if ($sponsoriser && !$sponsoriser->date_utilisation) {
                            for ($i = 0; $i < $qtySponsor; $i++) {
                                $qrUuid = Str::uuid()->toString();
                                $reservation = Reservation::create([
                                    'Id_Utilisateur' => $user->Id_Utilisateur,
                                    'id_festival' => $id,
                                    'Id_Manifestation' => null,
                                    'date_reservation' => now(),
                                    'Id_Statut' => 2,
                                    'mode_obtention' => 'partenariat',
                                    'prix_payer' => 0,
                                    'qr_code' => $qrUuid,
                                    'stripe_payment_id' => $paymentIntentId,
                                ]);

                                $reservationsCreated[] = [
                                    'reservation' => $reservation,
                                    'type' => 'Place sponsor',
                                    'prix' => 0
                                ];
                            }

                            Sponsoriser::where('Id_Festival', $id)
                                ->where('code_sponsor', $sponsorCode)
                                ->update(['date_utilisation' => now()]);
                        } else {
                            Log::warning('Code sponsor invalide ou déjà utilisé', [
                                'festival_id' => $id,
                                'sponsor_code' => $sponsorCode,
                            ]);
                        }
                    }

                    Log::info('Réservations créées pour festival', [
                        'user_id' => $user->Id_Utilisateur,
                        'festival_id' => $id,
                        'total_reservations' => count($reservationsCreated),
                        'session_id' => $sessionId,
                    ]);

                    try {
                        Mail::to($user->email)->send(new ReservationTicket($reservationsCreated, $festival, $user, 'festival'));
                    } catch (\Exception $e) {
                        Log::error('Erreur envoi mail billet festival: ' . $e->getMessage());
                    }

                    return view('payment.success', [
                        'type' => 'festival',
                        'festival' => $festival,
                        'reservations' => $reservationsCreated,
                        'totalAmount' => $metadata->total_amount ?? 0,
                    ]);
                    
                } elseif ($type === 'manifestation') {
                    $manifestation = Manifestation::findOrFail($id);
                    $quantity = (int)$request->get('quantity', 1);
                    
                    $reservationsCreated = [];

                    for ($i = 0; $i < $quantity; $i++) {
                        $qrUuid = Str::uuid()->toString();
                        
                        $reservation = Reservation::create([
                            'Id_Utilisateur' => $user->Id_Utilisateur,
                            'id_festival' => null,
                            'Id_Manifestation' => $id,
                            'date_reservation' => now(),
                            'Id_Statut' => 2,
                            'mode_obtention' => 'en_ligne',
                            'prix_payer' => $manifestation->prix ?? 0,
                            'qr_code' => $qrUuid,
                            'stripe_payment_id' => $paymentIntentId,
                        ]);

                        $reservationsCreated[] = [
                            'reservation' => $reservation,
                            'type' => 'Manifestation',
                            'prix' => $manifestation->prix ?? 0
                        ];
                    }

                    try {
                        Mail::to($user->email)->send(new ReservationTicket($reservationsCreated, $manifestation, $user, 'manifestation'));
                    } catch (\Exception $e) {
                        Log::error('Erreur envoi mail billet manifestation: ' . $e->getMessage());
                    }

                    return view('payment.success', [
                        'type' => 'manifestation',
                        'manifestation' => $manifestation,
                        'reservations' => $reservationsCreated,
                        'quantity' => $quantity,
                    ]);
                }
            });
        } catch (\Exception $e) {
            Log::error('Erreur création réservations', [
                'error' => $e->getMessage(),
                'session_id' => $sessionId,
            ]);
            
            // Generic error message for security
            return redirect()->route('dashboard')->with('error', 'Erreur lors de la validation du paiement. Veuillez contacter le support.');
        }

        return redirect()->route('dashboard');
    }

    /**
     * Page d'annulation
     */
    public function cancel()
    {
        Log::info('Utilisateur accède à la page d\'annulation paiement', [
            'user_id' => Auth::id()
        ]);
        return view('payment.cancel');
    }

    /**
     * Annuler une réservation avec remboursement partiel selon la politique
     */
    public function cancelReservation($id)
    {
        Log::info('Tentative d\'annulation réservation', [
            'reservation_id' => $id,
            'user_id' => Auth::id()
        ]);

        // 1. Démarrer une transaction et verrouiller la ligne pour éviter les accès concurrents
        return DB::transaction(function () use ($id) {
            $reservation = Reservation::where('Id_Reservation', $id)->lockForUpdate()->firstOrFail();
            $user = Auth::user();

            // 2. Sécurité : Vérifier que la réservation appartient à l'utilisateur
            if ($reservation->Id_Utilisateur !== $user->Id_Utilisateur) {
                Log::warning('Tentative d\'annulation réservation non autorisée', [
                    'reservation_id' => $id,
                    'user_id' => Auth::id(),
                    'owner_id' => $reservation->Id_Utilisateur
                ]);
                // Impossible de rediriger directement depuis une transaction si on veut rollback proprement,
                // mais ici on ne fait que de la lecture. On peut throw une exception ou return.
                // Pour simplifier l'UX, on retourne une réponse spécifique.
                return redirect()->back()->with('error', 'Action non autorisée.');
            }

            // 3. Vérifier si déjà remboursé ou annulé
            if ($reservation->Id_Statut == 3) { // 3 = Annulé
                Log::info('Tentative d\'annulation réservation déjà annulée', [
                    'reservation_id' => $id,
                    'user_id' => Auth::id()
                ]);
                return redirect()->back()->with('error', 'Cette réservation est déjà annulée.');
            }

            // 4. Récupérer la date de l'événement
            $dateEvenement = null;
            if ($reservation->festival) {
                $dateEvenement = $reservation->festival->date_debut;
            } elseif ($reservation->manifestation && $reservation->manifestation->session) {
                // Concaténer date et heure de la session si possible, sinon juste date
                $dateEvenement = $reservation->manifestation->session->date_;
            }

            if (!$dateEvenement) {
                 // Cas de secours si pas de date trouvée (ex: abo annuel ?)
                 return redirect()->back()->with('error', 'Impossible de déterminer la date de l\'événement.');
            }

            // 5. Calcul du montant à rembourser
            $now = now();
            // Utiliser Carbon pour s'assurer que dateEvenement est un objet Carbon
            $dateEvenement = Carbon::parse($dateEvenement);
            $heuresRestantes = $now->diffInHours($dateEvenement, false); // false pour avoir du négatif si passé

            if ($heuresRestantes < 0) {
                return redirect()->back()->with('error', 'L\'événement est passé, annulation impossible.');
            }

            $prixPaye = $reservation->prix_payer;
            $pourcentageRemboursement = 0;

            if ($heuresRestantes >= 48) {
                // Cas 1 : Plus de 48h avant -> 95% remboursé (5% de frais)
                $pourcentageRemboursement = 0.95;
            } else {
                // Cas 2 : Moins de 48h -> Dégressif linéaire
                // A 48h on est à 95%, à 0h on est à 0%
                // Formule : 0.95 * (HeuresRestantes / 48)
                $pourcentageRemboursement = 0.95 * ($heuresRestantes / 48);
            }

            $montantRembourse = round($prixPaye * $pourcentageRemboursement, 2);

            // 6. Exécution du remboursement Stripe et mise à jour BDD
            
            // Mise à jour de la BDD d'abord pour marquer 'Annulé' afin d'éviter tout autre process,
            // mais DANS la transaction. Si Stripe échoue, on rollback tout.
            $reservation->Id_Statut = 3; // Statut Annulé
            $reservation->save();

            if ($montantRembourse > 0) {
                Stripe::setApiKey(config('services.stripe.secret'));
                
                try {
                    // C'est ICI qu'on a besoin de l'ID Stripe stocké en base
                    if (!$reservation->stripe_payment_id) {
                        throw new \Exception("ID de paiement Stripe introuvable pour cette réservation.");
                    }

                    Refund::create([
                        'payment_intent' => $reservation->stripe_payment_id,
                        'amount' => (int)($montantRembourse * 100), // En centimes
                        'metadata' => ['reservation_id' => $reservation->Id_Reservation]
                    ]);

                } catch (\Exception $e) {
                    // Si Stripe échoue, la transaction DB sera annulée automatiquement via l'exception
                    // Mais nous devons relancer l'exception ou la gérer pour que le rollback se fasse.
                    // Ici on log et on throw pour que le catch global (hors transaction) ou le framework gère l'erreur 500
                    // Ou alors on return un redirect error, ce qui fera un commit implicite si on ne lance pas d'exception ?
                    // NON, un return dans une closure de transaction COMMITS la transaction.
                    // Donc il faut lancer une exception pour rollback.
                    Log::error('Erreur Remboursement Stripe: ' . $e->getMessage());
                    throw $e; 
                }
            }

            // Envoi du mail d'annulation (peut être hors transaction idéalement, mais ok ici)
            try {
                Mail::to($user->email)->send(new ReservationCancelled($reservation, $user, $montantRembourse));
            } catch (\Exception $e) {
                Log::error('Erreur envoi mail annulation: ' . $e->getMessage());
                // On ne bloque pas l'annulation pour un mail raté
            }

            return redirect()->back()->with('success', 'Réservation annulée. Remboursement de ' . $montantRembourse . '€ initié.');
        });
    }
}