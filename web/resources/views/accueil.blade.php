<!DOCTYPE html>
<html lang="fr">
    <head>
        <meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <title>{{ config('app.name', 'Festival Cale Sons') }}</title>

        <!-- Fonts -->
        <link rel="preconnect" href="https://fonts.bunny.net">
        <link href="https://fonts.bunny.net/css?family=figtree:400,500,600&display=swap" rel="stylesheet" />

        <!-- Scripts -->
        @vite(['resources/css/app.css', 'resources/js/app.js'])
    </head>
    <body class="font-sans antialiased bg-primary-50 dark:bg-primary-900">
        <!-- Header avec dégradé -->
        <div class="relative overflow-hidden">
            <!-- Dégradé inspiré du logo -->
            <div class="absolute inset-0 bg-gradient-to-b from-primary-600 via-primary-500 to-accent-900 dark:from-primary-800 dark:via-primary-700 dark:to-accent-900 opacity-95"></div>

            <!-- Navigation -->
            <nav class="relative z-10 px-6 py-4">
                <div class="max-w-7xl mx-auto flex justify-between items-center">
                    <div class="flex items-center space-x-4">
                        <img src="{{ asset('image/logopetit.png') }}" alt="Logo" class="h-20 w-auto" />
                        
                    </div>
                    <div class="flex gap-4">
                        @auth
                            <a href="{{ url('/dashboard') }}" class="px-6 py-2 bg-accent-100 text-primary-800 rounded-md hover:bg-accent-200 transition font-medium">
                                Tableau de bord
                            </a>
                        @else
                            <a href="{{ route('login') }}" class="px-6 py-2 text-accent-50 hover:text-accent-200 transition">
                                Connexion
                            </a>
                            @if (Route::has('register'))
                                <a href="{{ route('register') }}" class="px-6 py-2 bg-accent-400 text-primary-900 rounded-md hover:bg-accent-500 transition font-medium">
                                    Inscription
                                </a>
                            @endif
                        @endauth
                    </div>
                </div>
            </nav>

            <!-- Hero Section -->
            <div class="relative z-10 px-6 py-20 lg:py-32">
                <div class="max-w-7xl mx-auto text-center">
                    <h1 class="text-5xl lg:text-7xl font-bold text-accent-50 mb-6">
                        Festival Cale Sons
                    </h1>
                    <p class="text-xl lg:text-2xl text-accent-100 mb-8 max-w-3xl mx-auto">
                        Réservez vos places pour les prochaines éditions
                    </p>
                    <div class="flex gap-4 justify-center flex-wrap">
                        <a href="#editions" class="px-8 py-4 bg-accent-400 text-primary-900 rounded-lg hover:bg-accent-500 transition font-bold text-lg shadow-lg">
                            Voir les Éditions
                        </a>
                        <a href="{{ route('register') }}" class="px-8 py-4 bg-primary-800 text-accent-100 rounded-lg hover:bg-primary-900 transition font-medium text-lg border-2 border-accent-400">
                            Créer un Compte
                        </a>
                    </div>
                </div>
            </div>

            <!-- Pattern décoratif -->
            <div class="absolute bottom-0 left-0 right-0 h-16 bg-gradient-to-t from-primary-50 dark:from-primary-900 to-transparent"></div>
        </div>

        <!-- Section Actualités -->
        <section class="py-20 px-6 bg-primary-100 dark:bg-primary-800">
            <div class="max-w-7xl mx-auto">
                <h2 class="text-4xl font-bold text-primary-800 dark:text-accent-100 text-center mb-4">
                    Actualités
                </h2>
                <p class="text-center text-primary-600 dark:text-accent-200 mb-12 text-lg">
                    Restez informé des dernières nouvelles du Festival Cale Sons
                </p>

                <!-- Liste des actualités -->
                <div class="space-y-6">
                    @forelse ($actualites as $actu)
                        <div class="bg-white dark:bg-primary-700 rounded-lg shadow-lg overflow-hidden border-l-4 border-accent-400">
                            <div class="p-6">
                                <div class="flex items-start justify-between mb-3">
                                    <h3 class="text-2xl font-bold text-primary-800 dark:text-accent-100">
                                        {{ $actu->titre }}
                                    </h3>
                                    @if($actu->created_at)
                                        <span class="text-sm text-primary-500 dark:text-primary-400 whitespace-nowrap ml-4">{{ $actu->created_at->format('d/m/Y') }}</span>
                                    @endif
                                </div>
                                <p class="text-primary-700 dark:text-primary-200 text-base leading-relaxed">
                                    {{ $actu->message }}
                                </p>
                                @if($actu->staff && $actu->staff->personne)
                                    <p class="text-sm text-primary-500 dark:text-primary-400 mt-4">
                                        Par {{ $actu->staff->personne->prenom }} {{ $actu->staff->personne->nom }}
                                    </p>
                                @endif
                            </div>
                        </div>
                    @empty
                        <p class="text-primary-600 dark:text-primary-400 text-center">
                            Aucune actualité pour le moment. Restez à l'écoute !
                        </p>
                    @endforelse
                </div>

                <!-- Pagination -->
                @if($actualites->hasPages())
                    <div class="mt-12">
                        {{ $actualites->links() }}
                    </div>
                @endif
            </div>
        </section>

        <!-- Section Éditions à Venir -->
        <section id="editions" class="py-20 px-6">
            <div class="max-w-7xl mx-auto">
                <h2 class="text-4xl font-bold text-primary-800 dark:text-accent-100 text-center mb-4">
                    Prochaines Éditions
                </h2>
                <p class="text-center text-primary-600 dark:text-accent-200 mb-12 text-lg">
                    Découvrez les prochaines éditions du Festival Cale Sons
                </p>

                <!-- Grille pour les éditions -->
                <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-8">
                    @forelse ($festivals as $festival)
                        <div class="bg-white dark:bg-primary-800 rounded-lg shadow-lg overflow-hidden transform hover:-translate-y-2 transition-transform duration-300">
                            <div class="p-6">
                                <div class="flex items-center gap-4 mb-4">
                                    @if(!empty($festival->url_logo))
                                        <img src="{{ $festival->url_logo }}" alt="Festival" class="w-20 h-20 rounded-full object-cover flex-shrink-0">
                                    @endif
                                    <h3 class="text-2xl font-bold text-primary-800 dark:text-accent-100">{{ $festival->theme }}</h3>
                                </div>
                                <p class="text-primary-600 dark:text-primary-400 mt-3">
                                    Du {{ $festival->date_debut->format('d/m') }} au {{ (new \Carbon\Carbon($festival->date_fin))->format('d/m/Y') }}
                                </p>
                                <a href="/festivals/{{$festival->Id_Festival}}" class="px-4 py-2 bg-accent-400 text-primary-900 rounded-md hover:bg-accent-500 transition font-medium text-sm mt-4 inline-block">
                                    Découvrir la programmation
                                </a>
                                <a href="{{ route('reserver_festival', ['id' => $festival->Id_Festival]) }}" class="px-4 py-2 bg-accent-400 text-primary-900 rounded-md hover:bg-accent-500 transition font-medium text-sm mt-4 inline-block ml-2">
                                    Réserver
                                </a>
                            </div>
                        </div>
                    @empty
                        <p class="text-primary-600 dark:text-primary-400 col-span-full text-center">
                            Les éditions à venir seront bientôt annoncées.
                        </p>
                    @endforelse
                </div>
            </div>
        </section>

        <!-- Footer -->
        <footer class="bg-primary-800 dark:bg-primary-950 py-12 px-6">
            <div class="max-w-7xl mx-auto text-center">
                <div class="flex justify-center mb-6">
                    <img src="{{ asset('image/logopetit.png') }}" alt="Logo" class="h-16 w-auto" />
                </div>
                <p class="text-accent-100 mb-4">
                    <p class="text-accent-100 mb-2">© {{ date('Y') }} Festival Cale Sons. Tous droits réservés.</p>
                    <a href="{{ route('cgu') }}" class="text-accent-200 hover:text-accent-100 underline">Conditions Générales d’Utilisation</a>
                </p>
            </div>
        </footer>
    </body>
</html>
