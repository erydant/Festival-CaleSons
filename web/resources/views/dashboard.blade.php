<x-app-layout>
    <x-slot name="title">Tableau de bord</x-slot>
    <x-slot name="header">
        <h2 class="font-semibold text-xl text-primary-800 dark:text-accent-100 leading-tight">
            Mon Espace Festival
        </h2>
    </x-slot>

        <!-- Mes prochains événements -->
    <div class="py-12">
        <div class="max-w-7xl mx-auto sm:px-6 lg:px-8">
            <h2 class="text-2xl font-semibold leading-tight text-gray-800 dark:text-gray-200 mb-6">
                Mes prochains événements
            </h2>
            <div class="bg-white dark:bg-gray-800 overflow-hidden shadow-sm sm:rounded-lg">
                <div class="p-6 text-gray-900 dark:text-gray-100">
                    @if($upcomingReservations->isEmpty())
                        <p>Vous n'avez réservé aucun événement à venir.</p>
                    @else
                        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
                            <!-- Festivals -->
                            @foreach($upcomingReservations as $reservationsGroup)
                                @php
                                    $reservation = $reservationsGroup->first();
                                    $count = $reservationsGroup->count();
                                @endphp
                                @if($reservation->festival)
                                    <div class="bg-gray-100 dark:bg-gray-700 rounded-lg p-6">
                                        <div class="flex items-center gap-4 mb-4">
                                            @if(!empty($reservation->festival->url_logo))
                                                <img class="h-16 w-16 rounded-full object-cover" src="{{ $reservation->festival->url_logo }}" alt="{{ $reservation->festival->theme }}">
                                            @endif
                                            <h3 class="font-bold text-xl">{{ $reservation->festival->theme }}</h3>
                                        </div>
                                        <p class="mt-4">Du {{ $reservation->festival->date_debut->format('d/m') }} au {{ $reservation->festival->date_fin->format('d/m/Y') }}</p>
                                        <p class="mt-2 text-sm text-gray-500">{{ $count }} billet(s)</p>
                                        <div class="mt-4 flex flex-col space-y-2">
                                            <a href="{{ route('festival.detail', ['id' => $reservation->festival->Id_Festival]) }}" class="text-accent-600 dark:text-accent-400 hover:underline">
                                                Voir les détails →
                                            </a>
                                            <a href="{{ route('tickets.show', ['id' => $reservation->festival->Id_Festival, 'type' => 'festival']) }}" class="text-green-600 dark:text-green-400 hover:underline">
                                                Voir mes tickets →
                                            </a>
                                        </div>
                                    </div>
                                @endif
                            @endforeach
                        </div>
                    @endif
                </div>
            </div>
        </div>
    </div>

    <!-- Mes événements passés -->
    <div class="pb-12">
        <div class="max-w-7xl mx-auto sm:px-6 lg:px-8">
            <h2 class="text-2xl font-semibold leading-tight text-gray-800 dark:text-gray-200 mb-6">
                Mes événements passés
            </h2>
            <div class="bg-white dark:bg-gray-800 overflow-hidden shadow-sm sm:rounded-lg">
                <div class="p-6 text-gray-900 dark:text-gray-100">
                    @if($pastReservations->isEmpty())
                        <p>Vous n'avez aucun événement passé.</p>
                    @else
                        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
                            <!-- Festivals -->
                            @foreach($pastReservations as $reservationsGroup)
                                @php
                                    $reservation = $reservationsGroup->first();
                                    $count = $reservationsGroup->count();
                                @endphp
                                @if($reservation->festival)
                                    <div class="bg-gray-100 dark:bg-gray-700 rounded-lg p-6 opacity-75">
                                        <h3 class="font-bold text-xl mb-2">{{ $reservation->festival->theme }}</h3>
                                        <p class="mt-4">Du {{ $reservation->festival->date_debut->format('d/m') }} au {{ $reservation->festival->date_fin->format('d/m/Y') }}</p>
                                        <p class="mt-2 text-sm text-gray-500">{{ $count }} billet(s)</p>
                                        <div class="mt-4 flex flex-col space-y-2">
                                            <a href="{{ route('festival.detail', ['id' => $reservation->festival->Id_Festival]) }}" class="text-accent-600 dark:text-accent-400 hover:underline">
                                                Revoir les détails →
                                            </a>
                                        </div>
                                    </div>
                                @endif
                            @endforeach
                        </div>
                    @endif
                </div>
            </div>
        </div>
    </div>
</x-app-layout>
