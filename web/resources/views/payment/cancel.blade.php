<!DOCTYPE html>
<html lang="{{ str_replace('_', '-', app()->getLocale()) }}">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Paiement annulé - {{ config('app.name', 'Festival Cale Sons') }}</title>
    @vite(['resources/css/app.css', 'resources/js/app.js'])
</head>
<body class="font-sans antialiased bg-primary-800 dark:bg-primary-950 text-accent-50">
    <div class="container mx-auto p-8 min-h-screen flex items-center justify-center">
        <div class="max-w-2xl w-full">
            
            <!-- Icône d'annulation -->
            <div class="flex justify-center mb-8">
                <div class="relative">
                    <div class="w-32 h-32 bg-red-500 rounded-full flex items-center justify-center">
                        <svg xmlns="http://www.w3.org/2000/svg" class="h-20 w-20 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="3" d="M6 18L18 6M6 6l12 12" />
                        </svg>
                    </div>
                </div>
            </div>

            <!-- Carte principale -->
            <div class="bg-primary-700 rounded-lg shadow-2xl p-8 text-center">
                <h1 class="text-4xl font-bold text-white mb-4">Paiement annulé</h1>
                <p class="text-xl text-accent-200 mb-8">Votre réservation n'a pas été confirmée</p>

                <!-- Informations -->
                <div class="bg-primary-600 rounded-lg p-6 mb-8">
                    <div class="flex items-start gap-4 text-left">
                        <svg xmlns="http://www.w3.org/2000/svg" class="h-8 w-8 text-yellow-400 flex-shrink-0 mt-1" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                        </svg>
                        <div>
                            <h3 class="text-lg font-semibold text-white mb-2">Que s'est-il passé ?</h3>
                            <p class="text-accent-100 mb-4">
                                Vous avez annulé le processus de paiement ou fermé la fenêtre avant la fin de la transaction.
                            </p>
                            <p class="text-accent-200 text-sm">
                                Aucun montant n'a été débité de votre compte.
                            </p>
                        </div>
                    </div>
                </div>

                <!-- Ce que vous pouvez faire -->
                <div class="bg-accent-800 bg-opacity-30 rounded-lg p-6 mb-8">
                    <h3 class="text-lg font-semibold text-white mb-4">💡 Que faire maintenant ?</h3>
                    <ul class="text-left space-y-3 text-accent-100">
                        <li class="flex items-start gap-2">
                            <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5 text-accent-400 mt-0.5 flex-shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5l7 7-7 7" />
                            </svg>
                            <span>Vous pouvez réessayer votre réservation à tout moment</span>
                        </li>
                        <li class="flex items-start gap-2">
                            <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5 text-accent-400 mt-0.5 flex-shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5l7 7-7 7" />
                            </svg>
                            <span>Vérifiez que votre carte bancaire est valide</span>
                        </li>
                        <li class="flex items-start gap-2">
                            <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5 text-accent-400 mt-0.5 flex-shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5l7 7-7 7" />
                            </svg>
                            <span>Contactez-nous si vous rencontrez des difficultés</span>
                        </li>
                    </ul>
                </div>

                <!-- Boutons d'action -->
                <div class="flex flex-col sm:flex-row gap-4 justify-center">
                    <button onclick="window.history.back()" class="bg-accent-500 hover:bg-accent-600 text-white font-bold py-3 px-8 rounded-lg text-lg transition inline-flex items-center justify-center gap-2">
                        <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 10h10a8 8 0 018 8v2M3 10l6 6m-6-6l6-6" />
                        </svg>
                        Réessayer le paiement
                    </button>
                    <a href="{{ url('/') }}" class="bg-primary-600 hover:bg-primary-500 text-white font-bold py-3 px-8 rounded-lg text-lg transition inline-flex items-center justify-center gap-2">
                        <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6" />
                        </svg>
                        Retour à l'accueil
                    </a>
                </div>
            </div>

            <!-- Besoin d'aide -->
            <div class="bg-primary-700 rounded-lg p-6 mt-6 text-center">
                <h3 class="text-lg font-semibold text-white mb-2">Besoin d'aide ?</h3>
                <p class="text-accent-200 mb-4">Notre équipe est là pour vous assister</p>
                <a href="mailto:contact@festival.com" class="text-accent-400 hover:text-accent-300 underline inline-flex items-center gap-2">
                    <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 8l7.89 5.26a2 2 0 002.22 0L21 8M5 19h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z" />
                    </svg>
                    Contactez-nous
                </a>
            </div>
        </div>
    </div>
</body>
</html>