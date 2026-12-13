<?php

namespace App\Console\Commands;

use Illuminate\Console\Command;
use App\Models\Festival;
use App\Mail\ReviewRequest;
use Illuminate\Support\Facades\Mail;
use Carbon\Carbon;

class SendReviewRequests extends Command
{
    /**
     * The name and signature of the console command.
     *
     * @var string
     */
    protected $signature = 'mail:send-review-requests';

    /**
     * The console command description.
     *
     * @var string
     */
    protected $description = 'Envoie un email aux participants des festivals terminés hier pour demander un avis';

    /**
     * Execute the console command.
     */
    public function handle()
    {
        // Récupérer les festivals terminés hier
        $yesterday = Carbon::yesterday();
        $this->info("Recherche des festivals terminés le : " . $yesterday->format('Y-m-d'));

        // whereDate compare uniquement la partie date
        $festivals = Festival::whereDate('date_fin', $yesterday)->get();

        if ($festivals->isEmpty()) {
            $this->info("Aucun festival terminé trouvé pour cette date.");
            return;
        }

        foreach ($festivals as $festival) {
            $this->info("Traitement du festival : " . $festival->theme);

            // Récupérer les utilisateurs ayant une réservation CONFIRMÉE (Statut 1) pour ce festival
            $reservations = $festival->reservations()
                                    ->where('Id_Statut', 1) // Confirmé (basé sur PaymentController)
                                    ->with('utilisateur')
                                    ->get();

            // Filtrer pour avoir des utilisateurs uniques (un mail par user par festival)
            $users = $reservations->pluck('utilisateur')->unique('Id_Utilisateur');

            $count = 0;
            foreach ($users as $user) {
                if ($user && $user->email) {
                    try {
                        Mail::to($user->email)->send(new ReviewRequest($user, $festival));
                        $count++;
                    } catch (\Exception $e) {
                         $this->error("Erreur d'envoi à {$user->email} : " . $e->getMessage());
                    }
                }
            }
            
            $this->info("  -> $count emails envoyés.");
        }
        
        $this->info("Terminé.");
    }
}
