<x-app-layout>
    <x-slot name="title">Mes tickets</x-slot>
    <x-slot name="header">
        <h2 class="font-semibold text-xl text-primary-800 dark:text-accent-100 leading-tight">
            {{ __('Mes Tickets') }}
        </h2>
    </x-slot>

    <div class="py-12">
        <div class="max-w-7xl mx-auto sm:px-6 lg:px-8">
            @if (session('success'))
                <div class="bg-green-100 border border-green-400 text-green-700 px-4 py-3 rounded relative mb-4" role="alert">
                    <span class="block sm:inline">{{ session('success') }}</span>
                </div>
            @endif
            @if (session('error'))
                <div class="bg-red-100 border border-red-400 text-red-700 px-4 py-3 rounded relative mb-4" role="alert">
                    <span class="block sm:inline">{{ session('error') }}</span>
                </div>
            @endif

            <div class="bg-white dark:bg-gray-800 overflow-hidden shadow-sm sm:rounded-lg">
                <div class="p-6 text-gray-900 dark:text-gray-100">
                    <div class="mb-6">
                        <h3 class="text-2xl font-bold mb-2">
                            @if($type == 'festival')
                                {{ $event->theme }}
                            @else
                                {{ $event->titre }}
                            @endif
                        </h3>
                        <p class="text-gray-600 dark:text-gray-400">
                            @if($type == 'festival')
                                
                            @else
                                {{ $event->session->date_->format('d/m/Y') }}
                            @endif
                        </p>
                    </div>

                    <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
                        @foreach($reservations as $reservation)
                            @php
                                $colorClass = 'from-blue-500 to-indigo-600';
                                $badgeColor = 'bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-300';
                                $label = 'Billet Standard';
                                $price = $reservation->prix_payer;
                                $fullPrice = $event->prix;
                                
                                // Déterminer le type de billet pour les festivals
                                if ($type == 'festival' && $fullPrice > 0) {
                                    if (abs($price - $fullPrice) < 0.01) {
                                        $label = 'Plein Tarif';
                                        $colorClass = 'from-purple-600 to-indigo-700'; // Violet/Indigo pour Plein Tarif
                                        $badgeColor = 'bg-purple-100 text-purple-800 dark:bg-purple-900 dark:text-purple-300';
                                    } elseif (abs($price - ($fullPrice * 0.8)) < 0.01) {
                                        $label = 'Étudiant (-20%)';
                                        $colorClass = 'from-teal-500 to-emerald-600'; // Vert/Teal pour Étudiant
                                        $badgeColor = 'bg-teal-100 text-teal-800 dark:bg-teal-900 dark:text-teal-300';
                                    } elseif (abs($price - ($fullPrice * 0.7)) < 0.01) {
                                        $label = 'Enfant (-10 ans)';
                                        $colorClass = 'from-pink-500 to-rose-600'; // Rose pour Enfant
                                        $badgeColor = 'bg-pink-100 text-pink-800 dark:bg-pink-900 dark:text-pink-300';
                                    }
                                }
                            @endphp
                            
                            <div class="relative overflow-hidden rounded-xl shadow-md flex flex-col sm:flex-row bg-white dark:bg-gray-800 border border-gray-200 dark:border-gray-700 transition hover:shadow-lg">
                                <!-- Colored Strip -->
                                <div class="absolute left-0 top-0 bottom-0 w-2 bg-gradient-to-b {{ $colorClass }}"></div>
                                
                                <div class="p-5 pl-7 flex-1 flex flex-col justify-center">
                                    <div class="flex items-center gap-3 mb-3">
                                        <span class="px-2.5 py-0.5 text-xs font-bold uppercase tracking-wider rounded-full {{ $badgeColor }}">
                                            {{ $label }}
                                        </span>
                                        <span class="text-xs font-mono text-gray-400">#{{ $reservation->Id_Reservation }}</span>
                                    </div>
                                    <div class="flex items-start gap-2 mb-1">
                                        <svg class="w-5 h-5 text-gray-500 mt-1" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17.657 16.657L13.414 20.9a1.998 1.998 0 01-2.827 0l-4.244-4.243a8 8 0 1111.314 0z"></path><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 11a3 3 0 11-6 0 3 3 0 016 0z"></path></svg>
                                        <span class="text-base font-medium text-gray-800 dark:text-white">
                                            @if($type == 'festival')
                                                {{ $event->adresse }}
                                            @else
                                                {{ $event->session->lieu->nom_lieu ?? '' }} {{ $event->session->lieu->adresse ?? 'Lieu à confirmer' }}
                                            @endif
                                        </span>
                                    </div>
                                    <div class="text-sm text-gray-500 dark:text-gray-400 flex items-center gap-1">
                                        <svg class="w-3 h-3" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z"></path></svg>
                                        Acheté le {{ $reservation->date_reservation->format('d/m/Y') }}
                                    </div>
                                </div>
                                
                                <div class="bg-gray-50 dark:bg-gray-900/50 p-5 flex flex-col items-center justify-center gap-3 border-t sm:border-t-0 sm:border-l border-gray-100 dark:border-gray-700 min-w-[140px]">
                                    @if($reservation->Id_Statut != 3)
                                        <a href="{{ route('ticket.download', ['id' => $reservation->Id_Reservation]) }}" 
                                           class="w-full flex items-center justify-center gap-2 px-4 py-2 bg-white dark:bg-gray-800 border border-gray-300 dark:border-gray-600 hover:bg-gray-50 dark:hover:bg-gray-700 text-gray-700 dark:text-gray-200 font-medium rounded-lg transition-colors shadow-sm group">
                                            <svg class="w-5 h-5 text-gray-400 group-hover:text-primary-600 dark:group-hover:text-primary-400" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"></path></svg>
                                            <span>PDF</span>
                                        </a>
                                    @endif

                                    @if($reservation->Id_Statut != 3)
                                    <form action="{{ route('reservation.cancel', $reservation->Id_Reservation) }}" method="POST" class="w-full">
                                        @csrf
                                        <button type="submit" 
                                                class="w-full flex items-center justify-center gap-2 px-4 py-2 bg-red-50 dark:bg-red-900/20 border border-red-200 dark:border-red-800 hover:bg-red-100 dark:hover:bg-red-900/40 text-red-600 dark:text-red-400 font-medium rounded-lg transition-colors text-sm"
                                                onclick="return confirm('Êtes-vous sûr ? Cette action est irréversible.')">
                                            <span>Annuler</span>
                                        </button>
                                    </form>
                                    @else
                                        <span class="w-full text-center text-xs font-bold text-red-500 uppercase border border-red-500 rounded px-2 py-1 bg-red-50 dark:bg-red-900/10">
                                            Annulé
                                        </span>
                                    @endif
                                </div>
                            </div>
                        @endforeach
                    </div>

                    <!-- Slider Manifestations -->
                    @if($manifestationReservations->isNotEmpty())
                    <div class="mt-12 border-t border-gray-200 dark:border-gray-700 pt-8">
                        <h3 class="text-xl font-bold mb-6 text-gray-800 dark:text-gray-200">Mes Manifestations et Billets</h3>
                        
                        <div class="relative">
                            <!-- Horizontal Scroll Container -->
                            <div class="flex overflow-x-auto gap-6 pb-6 hide-scrollbar snap-x snap-mandatory">
                                @foreach($manifestationReservations as $manifId => $manifResas)
                                    @php
                                        $manif = $manifResas->first()->manifestation;
                                        if(!$manif) continue;
                                    @endphp
                                    
                                    <!-- Manifestation Card -->
                                    <div class="min-w-[350px] md:min-w-[400px] bg-white dark:bg-gray-800 border border-gray-200 dark:border-gray-700 rounded-xl overflow-hidden shadow-lg flex flex-col snap-center h-[450px]">
                                        <!-- Header of the card -->
                                        <div class="relative h-40 bg-gradient-to-r from-gray-900 to-gray-800 text-white overflow-hidden flex items-end">
                                            @if(!empty($manif->url_affiche))
                                                <img src="{{ $manif->url_affiche }}" alt="Affiche - {{ $manif->titre }}" class="absolute inset-0 w-full h-full object-cover">
                                                <div class="absolute inset-0 bg-gradient-to-t from-black via-black/60 to-transparent"></div>
                                            @endif
                                            <div class="absolute top-0 right-0 p-2 opacity-10">
                                                <svg class="w-24 h-24" fill="currentColor" viewBox="0 0 24 24"><path d="M11 5.882V19.24a1.76 1.76 0 01-3.417.592l-2.147-6.15M18 13a3 3 0 100-6M5.436 13.683A4.001 4.001 0 017 6h1.832a4 4 0 014 4v2m-3 10v-5m.512-12.872l1.295-2.071m-6.376 3.197l-1.396-1.436M7.5 3a3.5 3.5 0 11-7 0 3.5 3.5 0 017 0z"/></svg>
                                            </div>
                                            <div class="relative z-10 w-full p-5">
                                                <h4 class="font-bold text-xl truncate pr-4 text-white drop-shadow-lg">{{ $manif->titre }}</h4>
                                                <div class="mt-2 flex items-center gap-2 text-yellow-300 font-medium drop-shadow-md">
                                                    <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z"></path></svg>
                                                    <span>
                                                        @if($manif->session && $manif->session->date_)
                                                            {{ $manif->session->date_->format('d/m/Y') }}
                                                        @endif
                                                        @if($manif->session && $manif->session->heure_debut)
                                                             à {{ Carbon\Carbon::parse($manif->session->heure_debut)->format('H:i') }}
                                                        @endif
                                                    </span>
                                                </div>
                                                @if($manif->session->lieu)
                                                <p class="text-xs text-gray-100 mt-2 flex items-start drop-shadow-md">
                                                    <svg class="w-3 h-3 mr-1 mt-0.5 flex-shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17.657 16.657L13.414 20.9a1.998 1.998 0 01-2.827 0l-4.244-4.243a8 8 0 1111.314 0z"></path><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 11a3 3 0 11-6 0 3 3 0 016 0z"></path></svg>
                                                    {{ $manif->session->lieu->nom_lieu }} - {{ $manif->session->lieu->adresse }}
                                                </p>
                                                @endif
                                            </div>
                                        </div>
                                        
                                        <!-- Tickets List within the card -->
                                        <div class="p-4 flex-1 flex flex-col gap-3 overflow-y-auto custom-scrollbar bg-gray-50 dark:bg-gray-900/50">
                                            @foreach($manifResas as $resa)
                                                <div class="flex items-center justify-between p-4 bg-white dark:bg-gray-800 rounded-lg border border-gray-200 dark:border-gray-700 shadow-sm transition hover:shadow-md">
                                                    <!-- Info Billet -->
                                                    <div class="flex items-center gap-4">
                                                        <div class="w-10 h-10 rounded-full bg-gray-100 dark:bg-gray-700 flex items-center justify-center text-gray-600 dark:text-gray-300">
                                                            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 5v2m0 4v2m0 4v2M5 5a2 2 0 00-2 2v3a2 2 0 110 4v3a2 2 0 002 2h14a2 2 0 002-2v-3a2 2 0 110-4V7a2 2 0 00-2-2H5z"></path></svg>
                                                        </div>
                                                        <div>
                                                            <p class="text-xs font-bold text-gray-500 uppercase tracking-wide">Billet Standard</p>
                                                            <p class="font-mono text-base font-bold text-gray-800 dark:text-white">#{{ $resa->Id_Reservation }}</p>
                                                        </div>
                                                    </div>

                                                    <!-- Actions (Icones) -->
                                                    <div class="flex items-center gap-2">
                                                        <!-- Télécharger -->
                                                        @if($resa->Id_Statut != 3)
                                                            <a href="{{ route('ticket.download', ['id' => $resa->Id_Reservation]) }}" 
                                                               class="p-2 text-gray-400 hover:text-white hover:bg-pink-600 rounded-lg transition-all" 
                                                               title="Télécharger le ticket">
                                                                <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"></path></svg>
                                                            </a>
                                                        @endif

                                                        @if($resa->Id_Statut != 3)
                                                            <!-- Annuler -->
                                                            <form action="{{ route('reservation.cancel', $resa->Id_Reservation) }}" method="POST" class="inline-block m-0 p-0">
                                                                @csrf
                                                                <button type="submit" 
                                                                        onclick="return confirm('Êtes-vous sûr de vouloir annuler ce billet ?')"
                                                                        class="p-2 text-gray-400 hover:text-white hover:bg-red-600 rounded-lg transition-all cursor-pointer"
                                                                        title="Annuler le billet">
                                                                    <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
                                                                </button>
                                                            </form>
                                                        @else
                                                            <!-- Badge Annulé -->
                                                            <div class="px-2 py-1 bg-red-100 dark:bg-red-900/30 text-red-600 dark:text-red-400 text-xs font-bold uppercase rounded border border-red-200 dark:border-red-800 ml-2">
                                                                Annulé
                                                            </div>
                                                        @endif
                                                    </div>
                                                </div>
                                            @endforeach
                                        </div>
                                    </div>
                                @endforeach
                            </div>
                        </div>

                        <style>
                            .custom-scrollbar::-webkit-scrollbar {
                                width: 6px;
                            }
                            .custom-scrollbar::-webkit-scrollbar-track {
                                background: rgba(0, 0, 0, 0.05);
                            }
                            .dark .custom-scrollbar::-webkit-scrollbar-track {
                                background: rgba(255, 255, 255, 0.05);
                            }
                            .custom-scrollbar::-webkit-scrollbar-thumb {
                                background: rgba(0, 0, 0, 0.2);
                                border-radius: 10px;
                            }
                            .dark .custom-scrollbar::-webkit-scrollbar-thumb {
                                background: rgba(255, 255, 255, 0.2);
                            }
                            .custom-scrollbar::-webkit-scrollbar-thumb:hover {
                                background: rgba(0, 0, 0, 0.4);
                            }
                            .dark .custom-scrollbar::-webkit-scrollbar-thumb:hover {
                                background: rgba(255, 255, 255, 0.4);
                            }
                        </style>
                    </div>
                    @endif

                    <div class="mt-8">
                        <a href="{{ route('dashboard') }}" class="text-accent-600 dark:text-accent-400 hover:underline">
                            ← Retour au tableau de bord
                        </a>
                    </div>
                </div>
            </div>
        </div>
    </div>
</x-app-layout>
