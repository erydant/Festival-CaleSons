<!DOCTYPE html>
<html lang="{{ str_replace('_', '-', app()->getLocale()) }}">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Paiement réussi - {{ config('app.name', 'Festival Cale Sons') }}</title>
    @vite(['resources/css/app.css', 'resources/js/app.js'])
</head>
<body class="font-sans antialiased bg-primary-800 dark:bg-primary-950 text-accent-50">
    <div class="container mx-auto p-8 min-h-screen flex items-center justify-center">
        <div class="max-w-2xl w-full">
            
            <!-- Icône de succès animée -->
            <div class="flex justify-center mb-8">
                <div class="relative">
                    <div class="w-32 h-32 bg-green-500 rounded-full flex items-center justify-center animate-bounce">
                        <svg xmlns="http://www.w3.org/2000/svg" class="h-20 w-20 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="3" d="M5 13l4 4L19 7" />
                        </svg>
                    </div>
                    <!-- Cercles décoratifs -->
                    <div class="absolute inset-0 w-32 h-32 bg-green-400 rounded-full opacity-20 animate-ping"></div>
                </div>
            </div>

            <!-- Carte principale -->
            <div class="bg-primary-700 rounded-lg shadow-2xl p-8 text-center">
                <h1 class="text-4xl font-bold text-white mb-4">🎉 Paiement réussi !</h1>
                <p class="text-xl text-accent-200 mb-8">Votre réservation a été confirmée avec succès</p>

                @if(isset($type) && $type === 'festival')
                    <!-- Détails Festival -->
                    <div class="bg-primary-600 rounded-lg p-6 mb-6">
                        <div class="flex items-center justify-center gap-4 mb-4">
                            @if(!empty($festival->url_logo))
                                <img src="{{ $festival->url_logo }}" alt="Festival" class="w-20 h-20 rounded-full border-4 border-accent-500 object-cover">
                            @endif
                            <div class="text-left">
                                <h2 class="text-2xl font-bold text-white">{{ $festival->theme }}</h2>
                                <p class="text-accent-300 text-sm">Du {{ $festival->date_debut->format('d/m') }} au {{ $festival->date_fin->format('d/m/Y') }}</p>
                            </div>
                        </div>
                    </div>
                @else
                    <!-- Détails Manifestation -->
                    <div class="bg-primary-600 rounded-lg p-6 mb-6 overflow-hidden">
                        <div class="flex flex-col sm:flex-row items-center justify-center gap-6">
                            @if ($manifestation->url_affiche)
                                <img src="{{ $manifestation->url_affiche }}" alt="Affiche - {{ $manifestation->titre }}" class="w-32 h-auto object-contain border-4 border-accent-500 rounded-lg">
                            @else
                                <div class="w-32 h-40 bg-primary-500 rounded-lg flex items-center justify-center border-4 border-accent-500">
                                    <svg xmlns="http://www.w3.org/2000/svg" class="h-10 w-10 text-accent-300" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 5v2m0 4v2m0 4v2M5 5a2 2 0 00-2 2v3a2 2 0 110 4v3a2 2 0 002 2h14a2 2 0 002-2v-3a2 2 0 110-4V7a2 2 0 00-2-2H5z" />
                                    </svg>
                                </div>
                            @endif
                            <div class="text-left">
                                <h2 class="text-2xl font-bold text-white">{{ $manifestation->titre }}</h2>
                                <p class="text-accent-200 mt-1">Réservation confirmée</p>
                                @if($manifestation->session && $manifestation->session->date_)
                                    <p class="text-accent-300 text-sm mt-2">
                                        {{ $manifestation->session->date_->format('d/m/Y') }}
                                        @if($manifestation->session->heure_debut)
                                            à {{ $manifestation->session->heure_debut->format('H:i') }}
                                        @endif
                                    </p>
                                @endif
                                @if($manifestation->session && $manifestation->session->lieu)
                                    <p class="text-accent-300 text-sm">{{ $manifestation->session->lieu->nom_lieu }}</p>
                                @endif
                            </div>
                        </div>
                    </div>
                @endif

                <!-- Informations -->
                <div class="bg-accent-800 bg-opacity-30 rounded-lg p-6 mb-8">
                    <h3 class="text-lg font-semibold text-white mb-4">📧 Prochaines étapes</h3>
                    <ul class="text-left space-y-2 text-accent-100">
                        <li class="flex items-start gap-2">
                            <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5 text-accent-400 mt-0.5 flex-shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
                            </svg>
                            <span>Un email de confirmation vous a été envoyé</span>
                        </li>
                        <li class="flex items-start gap-2">
                            <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5 text-accent-400 mt-0.5 flex-shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
                            </svg>
                            <span>Vos billets sont disponibles dans votre espace personnel</span>
                        </li>
                        <li class="flex items-start gap-2">
                            <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5 text-accent-400 mt-0.5 flex-shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
                            </svg>
                            <span>Présentez vos billets à l'entrée de l'événement</span>
                        </li>
                    </ul>
                </div>

                <!-- Boutons d'action -->
                <div class="flex flex-col sm:flex-row gap-4 justify-center">
                    <a href="{{ route('dashboard') }}" class="bg-accent-500 hover:bg-accent-600 text-white font-bold py-3 px-8 rounded-lg text-lg transition inline-flex items-center justify-center gap-2">
                        <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6" />
                        </svg>
                        Voir mes réservations
                    </a>
                    <a href="{{ url('/') }}" class="bg-primary-600 hover:bg-primary-500 text-white font-bold py-3 px-8 rounded-lg text-lg transition inline-flex items-center justify-center gap-2">
                        <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6" />
                        </svg>
                        Retour à l'accueil
                    </a>
                </div>
            </div>

            <!-- Message de sécurité -->
            <div class="flex items-center justify-center gap-2 mt-6 text-accent-300 text-sm">
                <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z" />
                </svg>
                <span>Paiement sécurisé par Stripe</span>
            </div>
        </div>
    </div>
</body>
</html>