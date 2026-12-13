<!DOCTYPE html>
<html lang="{{ str_replace('_', '-', app()->getLocale()) }}">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Planning - {{ $festival->theme }}</title>

    <link rel="preconnect" href="https://fonts.bunny.net">
    <link href="https://fonts.bunny.net/css?family=figtree:400,500,600&display=swap" rel="stylesheet" />

    @vite(['resources/css/app.css', 'resources/js/app.js'])

    <style>
        .planning-wrap {
            overflow-x: auto;
            border-radius: 16px;
        }

        .planning-grid {
            display: grid;
            grid-template-columns: 90px repeat(var(--day-count), minmax(230px, 1fr));
            min-width: calc(90px + (var(--day-count) * 230px));
        }

        .planning-grid > div {
            border-right: 1px solid;
            border-bottom: 1px solid;
        }

        .dark .planning-grid > div {
            border-color: rgba(148, 163, 184, 0.2);
        }

        .planning-grid > div {
            border-color: rgba(45, 90, 108, 0.2);
        }

        .corner {
            position: sticky;
            top: 0;
            left: 0;
            z-index: 40;
        }

        .day-header {
            position: sticky;
            top: 0;
            z-index: 30;
        }

        .time-label {
            position: sticky;
            left: 0;
            z-index: 20;
        }

        .card {
            display: block;
            animation: rise 0.4s ease both;
            animation-delay: var(--delay, 0s);
        }

        .card + .card {
            margin-top: 10px;
        }

        @keyframes rise {
            from { opacity: 0; transform: translateY(8px); }
            to { opacity: 1; transform: translateY(0); }
        }

        @media (max-width: 900px) {
            .planning-grid {
                grid-template-columns: 70px repeat(var(--day-count), minmax(200px, 1fr));
                min-width: calc(70px + (var(--day-count) * 200px));
            }
        }
    </style>
</head>
<body class="font-sans antialiased bg-primary-50 dark:bg-primary-900">

    <!-- Header avec dégradé -->
    <div class="relative overflow-hidden bg-primary-600">
        <div class="absolute inset-0 bg-gradient-to-b from-primary-600 via-primary-500 to-accent-900 dark:from-primary-800 dark:via-primary-700 dark:to-accent-900 opacity-95"></div>
        
        <!-- Navigation -->
        <nav class="relative z-10 px-6 py-4">
            <div class="max-w-7xl mx-auto flex justify-between items-center">
                <a href="{{ url('/') }}" class="flex items-center space-x-4">
                    <img src="{{ asset('image/logopetit.png') }}" alt="Logo" class="h-20 w-auto" />
                    <div class="flex flex-col">
                        <span class="text-2xl font-bold text-accent-50">Festival</span>
                        <span class="text-2xl font-bold text-accent-50">Cale Sons</span>
                    </div>
                </a>
                <div class="flex gap-4">
                    <a href="{{ route('festival.detail', ['id' => $festival->Id_Festival]) }}" class="px-6 py-2 text-accent-50 hover:text-accent-200 transition">
                        Retour au festival
                    </a>
                    @auth
                        <!-- Correction: remplacer Dashboard par Tableau de bord -->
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
        <div class="relative z-10 px-6 py-16 lg:py-24">
            <div class="max-w-7xl mx-auto text-center">
                <h1 class="text-4xl lg:text-6xl font-bold text-accent-50 mt-2">
                    Planning {{ $festival->theme }}
                </h1>
                @if($festival->date_debut && $festival->date_fin)
                    <p class="text-xl text-accent-100 mt-4">
                        Du {{ $festival->date_debut->format('d/m/Y') }} au {{ $festival->date_fin->format('d/m/Y') }}
                    </p>
                @endif
            </div>
        </div>
        <div class="absolute bottom-0 left-0 right-0 h-16 bg-gradient-to-t from-primary-50 dark:from-primary-900 to-transparent"></div>
    </div>

    <main class="py-12 px-4">
        <div class="max-w-[1400px] mx-auto space-y-6">
            <div class="flex flex-wrap items-center justify-between gap-4">
                <div>
                    <h2 class="text-2xl font-semibold text-primary-800 dark:text-accent-100">Vue horaire du festival</h2>
                    <p class="text-sm text-primary-600 dark:text-primary-400 mt-1">Heure à gauche, jours en haut. Faites défiler horizontalement sur mobile.</p>
                </div>
                <div class="text-sm text-primary-600 dark:text-primary-400">Plage: 08:00 - 22:00</div>
            </div>

            @if(count($days) > 0)
                <div class="planning-wrap bg-white/50 dark:bg-primary-800/50 shadow-xl backdrop-blur-sm border border-primary-200 dark:border-primary-700">
                    <div class="planning-grid" style="--day-count: {{ count($days) }};">
                        <div class="corner bg-primary-700 dark:bg-primary-800 text-xs uppercase tracking-wider text-primary-100 dark:text-primary-300 p-4 font-semibold">Heure</div>
                        @foreach($days as $day)
                            <div class="day-header bg-gradient-to-br from-primary-600 to-primary-700 dark:from-primary-800 dark:to-primary-900 p-4">
                                <div class="text-base font-semibold text-accent-50">{{ ucfirst($day->locale('fr')->isoFormat('dddd')) }}</div>
                                <div class="text-xs text-primary-200 dark:text-primary-400 mt-1">{{ $day->format('d/m') }}</div>
                            </div>
                        @endforeach

                        @foreach($hours as $hour)
                            <div class="time-label bg-primary-50 dark:bg-primary-900/95 p-3.5 text-xs font-mono tracking-wide text-primary-600 dark:text-primary-400">{{ str_pad((string) $hour, 2, '0', STR_PAD_LEFT) }}:00</div>
                            @foreach($days as $day)
                                @php
                                    $dateKey = $day->format('Y-m-d');
                                    $slot = $grid[$dateKey][$hour] ?? [];
                                @endphp
                                <div class="cell bg-primary-50/30 dark:bg-primary-900/20 p-3 min-h-[110px]">
                                    @foreach($slot as $manifestation)
                                        @php
                                            $start = $manifestation->session?->heure_debut?->format('H:i');
                                            $end = $manifestation->session?->heure_fin?->format('H:i');
                                            $lieu = $manifestation->session?->lieu?->nom_lieu;
                                            $type = null;
                                            if ($manifestation->concert) { $type = 'concert'; }
                                            elseif ($manifestation->atelier) { $type = 'atelier'; }
                                            elseif ($manifestation->conference) { $type = 'conference'; }
                                            elseif ($manifestation->exposition) { $type = 'exposition'; }
                                        @endphp
                                        <a href="/manifestations/{{ $manifestation->Id_Manifestation }}" 
                                           class="card block p-3 rounded-lg bg-white dark:bg-primary-800 border border-primary-200 dark:border-primary-700 shadow-lg hover:shadow-xl hover:-translate-y-1 hover:border-accent-400 dark:hover:border-accent-500 transition-all duration-300 overflow-hidden" 
                                           style="--delay: {{ $loop->index * 0.03 }}s;">
                                            @if(!empty($manifestation->url_affiche))
                                                <img src="{{ $manifestation->url_affiche }}" alt="Affiche - {{ $manifestation->titre }}" class="w-full h-24 object-cover rounded mb-2">
                                            @endif
                                            <div class="text-sm font-semibold text-primary-800 dark:text-accent-100 leading-tight">{{ $manifestation->titre }}</div>
                                            <div class="text-xs text-primary-600 dark:text-primary-400 mt-1.5">
                                                {{ $start ?? 'TBA' }}@if($end) - {{ $end }}@endif
                                                @if($lieu) • {{ $lieu }}@endif
                                            </div>
                                            <div class="flex flex-wrap gap-1.5 mt-2.5">
                                                @if($type === 'concert')
                                                    <span class="text-[10px] px-2 py-0.5 rounded-full font-semibold bg-purple-100 dark:bg-purple-900/40 text-purple-800 dark:text-purple-200">🎵 Concert</span>
                                                @elseif($type === 'atelier')
                                                    <span class="text-[10px] px-2 py-0.5 rounded-full font-semibold bg-blue-100 dark:bg-blue-900/40 text-blue-800 dark:text-blue-200">🎨 Atelier</span>
                                                @elseif($type === 'conference')
                                                    <span class="text-[10px] px-2 py-0.5 rounded-full font-semibold bg-green-100 dark:bg-green-900/40 text-green-800 dark:text-green-200">🎤 Conférence</span>
                                                @elseif($type === 'exposition')
                                                    <span class="text-[10px] px-2 py-0.5 rounded-full font-semibold bg-amber-100 dark:bg-amber-900/40 text-amber-800 dark:text-amber-200">🖼 Exposition</span>
                                                @endif
                                                <span class="text-[10px] px-2 py-0.5 rounded-full font-semibold bg-primary-100 dark:bg-primary-700 text-primary-800 dark:text-primary-200">{{ $manifestation->prix > 0 ? $manifestation->prix . '€' : 'Gratuit' }}</span>
                                                @if($manifestation->public_vise)
                                                    <span class="text-[10px] px-2 py-0.5 rounded-full font-semibold bg-primary-100 dark:bg-primary-700 text-primary-700 dark:text-primary-300">{{ $manifestation->public_vise }}</span>
                                                @endif
                                            </div>
                                        </a>
                                    @endforeach
                                </div>
                            @endforeach
                        @endforeach
                    </div>
                </div>
            @else
                <div class="text-center py-20">
                    <div class="text-5xl mb-3">📅</div>
                    <div class="text-lg text-primary-800 dark:text-accent-100 font-semibold">Aucune manifestation planifiée pour le moment.</div>
                </div>
            @endif

            @if($tba->count() > 0)
                <div class="mt-10">
                    <h3 class="text-lg font-semibold text-primary-800 dark:text-accent-100 mb-4">Manifestations sans horaire précise</h3>
                    <div class="grid gap-4 md:grid-cols-2">
                        @foreach($tba as $manifestation)
                            <a href="/manifestations/{{ $manifestation->Id_Manifestation }}" 
                               class="card block rounded-lg bg-white dark:bg-primary-800 border border-primary-200 dark:border-primary-700 shadow-lg hover:shadow-xl hover:-translate-y-1 transition-all duration-300 overflow-hidden">
                                @if(!empty($manifestation->url_affiche))
                                    <img src="{{ $manifestation->url_affiche }}" alt="Affiche - {{ $manifestation->titre }}" class="w-full h-40 object-cover">
                                @endif
                                <div class="p-4">
                                    <div class="text-base font-semibold text-primary-800 dark:text-accent-100">{{ $manifestation->titre }}</div>
                                    <div class="text-sm text-primary-600 dark:text-primary-400 mt-2">Horaire à confirmer</div>
                                    <div class="flex flex-wrap gap-1.5 mt-3">
                                        <span class="text-xs px-2.5 py-1 rounded-full font-semibold bg-primary-100 dark:bg-primary-700 text-primary-800 dark:text-primary-200">{{ $manifestation->prix > 0 ? $manifestation->prix . '€' : 'Gratuit' }}</span>
                                    </div>
                                </div>
                            </a>
                        @endforeach
                    </div>
                </div>
            @endif
        </div>
    </main>

    <!-- Footer -->
    <footer class="bg-primary-800 dark:bg-primary-950 text-accent-50 py-12 px-6 mt-20">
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
