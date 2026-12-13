<!DOCTYPE html>
<html lang="{{ str_replace('_', '-', app()->getLocale()) }}">
<head>
    <meta charset="utf-t">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>{{ $manifestation->titre }} - Cale Sons</title>

    <!-- Fonts -->
    <link rel="preconnect" href="https://fonts.bunny.net">
    <link href="https://fonts.bunny.net/css?family=figtree:400,500,600&display=swap" rel="stylesheet" />

    <!-- Scripts -->
    @vite(['resources/css/app.css', 'resources/js/app.js'])
</head>
<body class="font-sans antialiased bg-primary-50 dark:bg-primary-900">

    <!-- Header -->
    <div class="relative overflow-hidden bg-primary-600">
        <div class="absolute inset-0 bg-gradient-to-b from-primary-600 via-primary-500 to-accent-900 dark:from-primary-800 dark:via-primary-700 dark:to-accent-900 opacity-95"></div>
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
                    @auth
                        <a href="{{ url('/dashboard') }}" class="px-6 py-2 bg-accent-100 text-primary-800 rounded-md hover:bg-accent-200 transition font-medium">Tableau de bord</a>
                    @else
                        <a href="{{ route('login') }}" class="px-6 py-2 text-accent-50 hover:text-accent-200 transition">Connexion</a>
                        @if (Route::has('register'))
                            <a href="{{ route('register') }}" class="px-6 py-2 bg-accent-400 text-primary-900 rounded-md hover:bg-accent-500 transition font-medium">Inscription</a>
                        @endif
                    @endauth
                </div>
            </div>
        </nav>
    </div>

    <!-- Main Content -->
    <main class="py-20 px-6">
        <div class="max-w-7xl mx-auto bg-white dark:bg-primary-800 rounded-lg shadow-xl overflow-hidden">
            <div class="relative p-12">
                @if($festival)
                    <div class="absolute top-6 left-6">
                        <a href="/festivals/{{$festival->Id_Festival}}" class="text-primary-600 dark:text-gray-300 hover:underline">
                            ← Retour au festival
                        </a>
                    </div>
                @endif
                <div class="flex flex-col items-center text-center">

                    <h1 class="text-4xl font-bold text-primary-800 dark:text-white mb-6 mt-6">{{ $manifestation->titre }}</h1>
                    
                    @if(!empty($manifestation->url_affiche))
                        <img src="{{ $manifestation->url_affiche }}" alt="Affiche - {{ $manifestation->titre }}" class="w-full max-w-sm h-auto object-contain rounded-lg shadow-lg mb-6 border-4 border-primary-200 dark:border-primary-700">
                    @endif
                    
                    <p class="text-lg text-primary-600 dark:text-gray-200 mb-6">{{ $manifestation->resume }}</p>

                    <!-- Type de Manifestation -->
                    <div class="mb-8 inline-block">
                        @if($manifestation->atelier)
                            <span class="px-6 py-2 bg-blue-500 dark:bg-blue-600 text-white rounded-full font-semibold">Atelier</span>
                        @elseif($manifestation->concert)
                            <span class="px-6 py-2 bg-purple-500 dark:bg-purple-600 text-white rounded-full font-semibold">Concert</span>
                        @elseif($manifestation->conference)
                            <span class="px-6 py-2 bg-green-500 dark:bg-green-600 text-white rounded-full font-semibold">Conférence</span>
                        @elseif($manifestation->exposition)
                            <span class="px-6 py-2 bg-orange-500 dark:bg-orange-600 text-white rounded-full font-semibold">Exposition</span>
                        @endif
                    </div>

                    <div class="grid grid-cols-1 md:grid-cols-2 gap-6 text-base w-full">
                        <!-- Date and Time -->
                        <div class="bg-primary-100 dark:bg-primary-700/50 p-4 rounded-lg">
                            <p class="font-semibold text-primary-700 dark:text-white">Date et Heure</p>
                            <p class="text-primary-600 dark:text-gray-300">
                                @if($manifestation->session?->date_)
                                    Le {{ $manifestation->session->date_->format('d/m/Y') }}
                                    @if($manifestation->session->heure_debut)
                                        de {{ $manifestation->session->heure_debut->format('H:i') }}
                                    @endif
                                    @if($manifestation->session->heure_fin)
                                        à {{ $manifestation->session->heure_fin->format('H:i') }}
                                    @endif
                                @else
                                    Date à confirmer
                                @endif
                            </p>
                        </div>

                        <!-- Location -->
                        <div class="bg-primary-100 dark:bg-primary-700/50 p-4 rounded-lg">
                            <p class="font-semibold text-primary-700 dark:text-white">Lieu</p>
                            <p class="text-primary-600 dark:text-gray-300">{{ $manifestation->session?->lieu?->nom_lieu ?? 'Lieu à déterminer' }}</p>
                        </div>

                        <!-- Price -->
                        <div class="bg-primary-100 dark:bg-primary-700/50 p-4 rounded-lg">
                            <p class="font-semibold text-primary-700 dark:text-white">Tarif</p>
                            <p class="text-primary-600 dark:text-gray-300">{{ $manifestation->prix > 0 ? $manifestation->prix . ' €' : 'Gratuit' }}</p>
                        </div>

                        <!-- Jauge -->
                        <div class="bg-primary-100 dark:bg-primary-700/50 p-4 rounded-lg">
                            <p class="font-semibold text-primary-700 dark:text-white">Capacité</p>
                            <p class="text-primary-600 dark:text-gray-300" id="capacity-text">
                                @if(isset($maxCapacity) && $maxCapacity > 0)
                                    <span id="places-reserved">{{ $reserved }}</span> / <span id="places-total">{{ $maxCapacity }}</span> places réservées
                                @else
                                    Illimitée
                                @endif
                            </p>
                        </div>
                    </div>

                    <div class="mt-8 text-center">
                        <a href="{{ route('reserver_manifestation', ['id' => $manifestation->Id_Manifestation]) }}" class="mb-6 inline-block px-8 py-3 bg-accent-400 text-primary-900 rounded-md hover:bg-accent-500 transition font-bold text-lg">
                            Réserver ma place
                        </a>
                    </div>

                    <!-- Section Artistes, Intervenants et Animateurs -->
                    @if($artistes->count() > 0 || $intervenants->count() > 0 || $animateurs->count() > 0)
                    <div class="w-full mt-20 border-t pt-10 border-primary-200 dark:border-primary-700">
                        <div class="grid grid-cols-1 md:grid-cols-3 gap-8 max-w-6xl mx-auto">
                            <!-- Artistes -->
                            @if($artistes->count() > 0)
                            <div class="flex flex-col">
                                <h3 class="text-xl font-bold text-purple-700 dark:text-purple-300 mb-6 flex items-center justify-center">
                                    <svg class="w-6 h-6 mr-2" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="currentColor">
                                        <path d="M21 19V5c0-1.1-.9-2-2-2H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2zM8.5 13.5l2.5 3.01L14.5 12l4.5 6H5l3.5-4.5z"/>
                                    </svg>
                                    Artistes
                                </h3>
                                <div class="space-y-4">
                                    @foreach($artistes as $artiste)
                                    <div class="bg-purple-950/40 dark:bg-purple-950/60 p-4 rounded-lg border border-purple-700/50 dark:border-purple-700/50">
                                        <p class="font-semibold text-primary-800 dark:text-white">
                                            {{ $artiste->personne?->prenom ?? '' }} {{ $artiste->personne?->nom ?? 'Artiste' }}
                                        </p>
                                        @if($artiste->domaine)
                                            <p class="text-sm text-primary-600 dark:text-gray-300 mt-1">{{ $artiste->domaine }}</p>
                                        @endif
                                    </div>
                                    @endforeach
                                </div>
                            </div>
                            @endif

                            <!-- Intervenants -->
                            @if($intervenants->count() > 0)
                            <div class="flex flex-col">
                                <h3 class="text-xl font-bold text-green-600 dark:text-green-400 mb-6 flex items-center justify-center">
                                    <svg class="w-6 h-6 mr-2" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="currentColor">
                                        <path d="M12 12c2.21 0 4-1.79 4-4s-1.79-4-4-4-4 1.79-4 4 1.79 4 4 4zm0 2c-2.67 0-8 1.34-8 4v2h16v-2c0-2.66-5.33-4-8-4z"/>
                                    </svg>
                                    Intervenants
                                </h3>
                                <div class="space-y-4">
                                    @foreach($intervenants as $intervenant)
                                    <div class="bg-green-950/40 dark:bg-green-950/60 p-4 rounded-lg border border-green-700/50 dark:border-green-700/50">
                                        <p class="font-semibold text-primary-800 dark:text-white">
                                            {{ $intervenant->personne?->prenom ?? '' }} {{ $intervenant->personne?->nom ?? 'Intervenant' }}
                                        </p>
                                        @if($intervenant->specialite)
                                            <p class="text-sm text-primary-600 dark:text-gray-300 mt-1">{{ $intervenant->specialite }}</p>
                                        @endif
                                        @if($intervenant->organisme)
                                            <p class="text-xs text-primary-500 dark:text-gray-400 mt-1">{{ $intervenant->organisme }}</p>
                                        @endif
                                    </div>
                                    @endforeach
                                </div>
                            </div>
                            @endif

                            <!-- Animateurs -->
                            @if($animateurs->count() > 0)
                            <div class="flex flex-col">
                                <h3 class="text-xl font-bold text-blue-600 dark:text-blue-400 mb-6 flex items-center justify-center">
                                    <svg class="w-6 h-6 mr-2" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="currentColor">
                                        <path d="M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm0 3c1.66 0 3 1.34 3 3s-1.34 3-3 3-3-1.34-3-3 1.34-3 3-3zm0 14.2c-2.5 0-4.71-1.28-6-3.22.03-1.99 4-3.08 6-3.08 1.99 0 5.97 1.09 6 3.08-1.29 1.94-3.5 3.22-6 3.22z"/>
                                    </svg>
                                    Animateurs
                                </h3>
                                <div class="space-y-4">
                                    @foreach($animateurs as $animateur)
                                    <div class="bg-blue-950/40 dark:bg-blue-950/60 p-4 rounded-lg border border-blue-700/50 dark:border-blue-700/50">
                                        <p class="font-semibold text-primary-800 dark:text-white">
                                            {{ $animateur->personne?->prenom ?? '' }} {{ $animateur->personne?->nom ?? 'Animateur' }}
                                        </p>
                                        @if($animateur->domaine)
                                            <p class="text-sm text-primary-600 dark:text-gray-300 mt-1">{{ $animateur->domaine }}</p>
                                        @endif
                                        @if($animateur->experience)
                                            <p class="text-xs text-primary-500 dark:text-gray-400 mt-1">{{ $animateur->experience }} ans d'expérience</p>
                                        @endif
                                    </div>
                                    @endforeach
                                </div>
                            </div>
                            @endif
                        </div>
                    </div>
                    @endif

                    <!-- Section Avis -->
                    @if(isset($manifestation) && ($manifestation->avis->count() > 0 || $manifestation->estTermine()))
                    <div class="w-full mt-20 border-t pt-10 border-primary-200 dark:border-primary-700">
                        <h2 class="text-2xl font-bold text-primary-800 dark:text-accent-100 text-center mb-8">
                            Avis des spectateurs
                        </h2>

                        <!-- Formulaire d'ajout d'avis -->
                        @if($manifestation->estTermine())
                            @auth
                            <div class="max-w-4xl mx-auto bg-primary-50 dark:bg-primary-900 p-6 rounded-lg shadow mb-10">
                                <h3 class="text-lg font-bold text-primary-800 dark:text-accent-100 mb-4">Laisser un avis</h3>
                                @if(session('success'))
                                    <div class="bg-green-100 border border-green-400 text-green-700 px-4 py-3 rounded relative mb-4" role="alert">
                                        <span class="block sm:inline">{{ session('success') }}</span>
                                    </div>
                                @endif
                                @if($errors->any())
                                    <div class="bg-red-100 border border-red-400 text-red-700 px-4 py-3 rounded relative mb-4" role="alert">
                                        <ul>
                                            @foreach ($errors->all() as $error)
                                                <li>{{ $error }}</li>
                                            @endforeach
                                        </ul>
                                    </div>
                                @endif
                                <form action="{{ route('avis.store') }}" method="POST">
                                    @csrf
                                    <input type="hidden" name="manifestation_id" value="{{ $manifestation->Id_Manifestation }}">
                                    <div class="mb-4" x-data="{ rating: 0, hoverRating: 0 }">
                                        <label class="block text-primary-700 dark:text-gray-300 font-bold mb-2">Note</label>
                                        <input type="hidden" name="note" :value="rating" required>
                                        <div class="flex items-center justify-center space-x-1" @mouseleave="hoverRating = 0">
                                            <template x-for="i in 5">
                                                <div class="relative w-8 h-8 cursor-pointer" 
                                                     @mousemove="
                                                        rect = $el.getBoundingClientRect();
                                                        x = $event.clientX - rect.left;
                                                        if (x < rect.width / 2) hoverRating = i - 0.5;
                                                        else hoverRating = i;
                                                     "
                                                     @click="rating = hoverRating"
                                                >
                                                    <svg class="w-full h-full text-gray-300" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="currentColor">
                                                        <path d="M12 17.27L18.18 21l-1.64-7.03L22 9.24l-7.19-.61L12 2 9.19 8.63 2 9.24l5.46 4.73L5.82 21z"/>
                                                    </svg>
                                                    
                                                    <div class="absolute top-0 left-0 h-full overflow-hidden pointer-events-none" 
                                                         :style="'width: ' + (
                                                             (hoverRating || rating) >= i ? '100%' : 
                                                             ((hoverRating || rating) >= i - 0.5 ? '50%' : '0%')
                                                         )">
                                                        <svg class="w-8 h-8 text-yellow-400" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="currentColor">
                                                            <path d="M12 17.27L18.18 21l-1.64-7.03L22 9.24l-7.19-.61L12 2 9.19 8.63 2 9.24l5.46 4.73L5.82 21z"/>
                                                        </svg>
                                                    </div>
                                                </div>
                                            </template>
                                            <span class="ml-2 font-bold text-lg text-primary-700 dark:text-gray-300" x-text="(hoverRating || rating) ? (hoverRating || rating) : ''"></span>
                                        </div>
                                    </div>
                                    <div class="mb-4" x-data="{ count: 0 }" x-init="count = $refs.commInput.value.length">
                                        <label for="comm" class="block text-primary-700 dark:text-gray-300 font-bold mb-2">Commentaire (Max 200 caractères)</label>
                                        <textarea x-ref="commInput" @input="count = $refs.commInput.value.length" id="comm" name="comm" rows="3" maxlength="200" class="w-full px-3 py-2 border rounded-md dark:bg-primary-700 dark:text-white dark:border-primary-600">{{ old('comm') }}</textarea>
                                        <div class="text-right text-xs text-gray-500 dark:text-gray-400 mt-1">
                                            <span x-text="count"></span> / 200
                                        </div>
                                    </div>
                                    <button type="submit" class="bg-accent-400 text-primary-900 px-4 py-2 rounded-md hover:bg-accent-500 transition font-bold">Envoyer l'avis</button>
                                </form>
                            </div>
                            @else
                            <div class="text-center mb-10">
                                <p class="text-primary-600 dark:text-gray-300">Connectez-vous pour laisser un avis.</p>
                                <a href="{{ route('login') }}" class="text-accent-600 dark:text-accent-400 hover:underline">Se connecter</a>
                            </div>
                            @endauth
                        @endif

                        <div id="avis-list" class="space-y-6"></div>
                        <p id="avis-empty" class="text-primary-600 dark:text-primary-400 text-center hidden">Aucun avis pour le moment.</p>
                    </div>
                    @endif
                </div>
            </div>
        </div>
    </main>

    <!-- Footer -->
    <footer class="bg-primary-800 dark:bg-primary-950 py-12 px-6 mt-20">
        <div class="max-w-7xl mx-auto text-center">
            <p class="text-accent-100 mb-2">© {{ date('Y') }} Festival Cale Sons. Tous droits réservés.</p>
            <a href="{{ route('cgu') }}" class="text-accent-200 hover:text-accent-100 underline">Conditions Générales d’Utilisation</a>
        </div>
    </footer>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            const reservedSpan = document.getElementById('places-reserved');
            const totalSpan = document.getElementById('places-total');
            const avisList = document.getElementById('avis-list');
            const avisEmpty = document.getElementById('avis-empty');
            const manifestId = "{{ $manifestation->Id_Manifestation }}";

            function fetchPlaces() {
                if (!reservedSpan || !totalSpan) return;
                fetch(`/api/manifestations/${manifestId}/places`)
                    .then(response => response.json())
                    .then(data => {
                        if (data.total !== null) {
                            reservedSpan.innerText = data.reserved;
                            totalSpan.innerText = data.total;
                        }
                    })
                    .catch(console.error);
            }

            function escapeHtml(value) {
                return String(value)
                    .replace(/&/g, '&amp;')
                    .replace(/</g, '&lt;')
                    .replace(/>/g, '&gt;')
                    .replace(/"/g, '&quot;')
                    .replace(/'/g, '&#039;');
            }

            function renderStars(note) {
                const n = typeof note === 'number' ? note : parseFloat(note) || 0;
                const baseStar = '<svg class="w-full h-full text-gray-300 fill-current" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path d="M12 17.27L18.18 21l-1.64-7.03L22 9.24l-7.19-.61L12 2 9.19 8.63 2 9.24l5.46 4.73L5.82 21z"/></svg>';
                const fillStar = '<svg class="w-5 h-5 text-yellow-400 fill-current" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path d="M12 17.27L18.18 21l-1.64-7.03L22 9.24l-7.19-.61L12 2 9.19 8.63 2 9.24l5.46 4.73L5.82 21z"/></svg>';
                let html = '';
                for (let i = 1; i <= 5; i++) {
                    let width = 0;
                    if (n >= i) width = 100;
                    else if (n >= i - 0.5) width = 50;
                    html += `
                        <div class="relative w-5 h-5">
                            ${baseStar}
                            <div class="absolute top-0 left-0 h-full overflow-hidden" style="width: ${width}%">
                                ${fillStar}
                            </div>
                        </div>`;
                }
                return html;
            }

            function fetchAvis() {
                if (!avisList || !avisEmpty) return;
                fetch(`/api/manifestations/${manifestId}/avis`)
                    .then(response => response.json())
                    .then(data => {
                        if (!Array.isArray(data) || data.length === 0) {
                            avisList.innerHTML = '';
                            avisEmpty.classList.remove('hidden');
                            return;
                        }

                        avisEmpty.classList.add('hidden');
                        avisList.innerHTML = data.map(avi => {
                            const auteur = escapeHtml(avi.auteur || 'Anonyme');
                            const date = avi.date ? `le ${escapeHtml(avi.date)}` : '';
                            const comm = escapeHtml(avi.comm || '');
                            const stars = renderStars(avi.note);

                            return `
                                <div class="bg-primary-50 dark:bg-primary-700/50 rounded-lg p-4">
                                    <div class="flex justify-between items-center mb-2">
                                        <div class="w-1/3 text-left">
                                            <span class="font-bold text-primary-800 dark:text-accent-100">${auteur}</span>
                                        </div>
                                        <div class="w-1/3 text-center">
                                            <span class="text-sm text-gray-500 dark:text-gray-400">${date}</span>
                                        </div>
                                        <div class="w-1/3 flex justify-end">
                                            ${stars}
                                        </div>
                                    </div>
                                    <p class="text-primary-600 dark:text-gray-300">${comm}</p>
                                </div>`;
                        }).join('');
                    })
                    .catch(console.error);
            }

            fetchPlaces();
            setInterval(fetchPlaces, 5000);

            fetchAvis();
            setInterval(fetchAvis, 5000);
        });
    </script>
</body>
</html>
