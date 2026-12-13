<!DOCTYPE html>
<html lang="{{ str_replace('_', '-', app()->getLocale()) }}">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Programmation - {{ $festival->theme }}</title>

    <!-- Fonts -->
    <link rel="preconnect" href="https://fonts.bunny.net">
    <link href="https://fonts.bunny.net/css?family=figtree:400,500,600&display=swap" rel="stylesheet" />

    <!-- Scripts -->
    @vite(['resources/css/app.css', 'resources/js/app.js'])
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

        <!-- Hero Section de la page -->
        <div class="relative z-10 px-6 py-16 lg:py-24">
            <div class="max-w-7xl mx-auto text-center">
                <h1 class="text-4xl lg:text-6xl font-bold text-accent-50 mt-2">
                    {{ $festival->theme }}
                </h1>
            </div>
        </div>
        <div class="absolute bottom-0 left-0 right-0 h-16 bg-gradient-to-t from-primary-50 dark:from-primary-900 to-transparent"></div>
    </div>

    <!-- Section de la programmation -->
    <section id="programmation" class="py-20 px-6">
        <div class="max-w-7xl mx-auto">
            <h2 class="text-4xl font-bold text-primary-800 dark:text-accent-100 text-center mb-12">
                Les Manifestations
            </h2>
            <div class="flex justify-center gap-4 mb-8">
                <a href="{{ url('/') }}" class="px-6 py-3 bg-primary-600 hover:bg-primary-700 text-white rounded-md transition font-medium">
                    Retour à l'accueil
                </a>
                <a href="{{ route('festival.planning', ['id' => $festival->Id_Festival]) }}" class="px-6 py-3 bg-accent-400 text-primary-900 rounded-md hover:bg-accent-500 transition font-medium">
                    Voir le planning
                </a>
            </div>

            <!-- Grille pour les manifestations -->
            <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-8">
                @forelse ($festival->manifestations as $manifestation)
                    <div class="bg-white dark:bg-primary-800 rounded-lg shadow-lg overflow-hidden flex flex-col">
                        @if(!empty($manifestation->url_affiche))
                            <img src="{{ $manifestation->url_affiche }}" alt="Affiche - {{ $manifestation->titre }}" class="w-full h-48 object-cover">
                        @endif
                        <div class="p-6 flex-grow">
                            <h3 class="text-xl font-bold text-primary-800 dark:text-accent-100">{{ $manifestation->titre }}</h3>
                            <p class="text-primary-600 dark:text-primary-400 mt-2 text-sm">
                                {{ $manifestation->resume }}
                            </p>
                        </div>
                        <div class="p-6 bg-primary-100 dark:bg-primary-700/50">
                            <p class="text-sm font-semibold text-primary-700 dark:text-accent-200">
                                @if(optional($manifestation->session)->date_)
                                    Le {{ optional($manifestation->session)->date_->format('d/m/Y') }}@if(optional($manifestation->session)->heure_debut) à {{ optional($manifestation->session)->heure_debut->format('H:i') }}@endif
                                @else
                                    Date à confirmer
                                @endif
                            </p>
                            <p class="text-sm text-primary-600 dark:text-primary-400 mt-1">
                                Lieu : {{ optional(optional($manifestation->session)->lieu)->nom_lieu ?? 'À déterminer' }}
                            </p>
                            <div class="mt-4 flex justify-between items-center">
                                <span class="font-semibold px-3 py-1 rounded-full text-sm {{ $manifestation->prix > 0 ? 'bg-blue-200 text-blue-800 dark:bg-blue-900 dark:text-blue-200' : 'bg-green-200 text-green-800 dark:bg-green-900 dark:text-green-200' }}">
                                    {{ $manifestation->prix > 0 ? $manifestation->prix . ' €' : 'Gratuit' }}
                                </span>
                                <a href="{{ route('reserver_manifestation', ['id' => $manifestation->Id_Manifestation]) }}" class="px-4 py-2 bg-accent-400 text-primary-900 rounded-md hover:bg-accent-500 transition font-medium text-sm">
                                    Réserver
                                </a>
                                <a href="/manifestations/{{$manifestation->Id_Manifestation}}" class="px-4 py-2 bg-accent-400 text-primary-900 rounded-md hover:bg-accent-500 transition font-medium text-sm">
                                    Détails
                                </a>
                            </div>
                        </div>
                    </div>
                @empty
                    <p class="text-primary-600 dark:text-primary-400 col-span-full text-center text-lg">
                        La programmation pour cette édition sera bientôt disponible. Restez connectés !
                    </p>
                @endforelse
            </div>

            <!-- Section Sponsors -->
            <h2 class="text-4xl font-bold text-primary-800 dark:text-accent-100 text-center mb-12 mt-20">
                Les Sponsors
            </h2>

            <!-- Grille pour les sponsors -->
            <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-8">
                @forelse ($festival->sponsors as $sponsor)
                    <div class="bg-white dark:bg-primary-800 rounded-lg shadow-lg overflow-hidden flex flex-col">
                        <div class="p-6 flex-grow">
                            <h3 class="text-xl font-bold text-primary-800 dark:text-accent-100">{{ $sponsor->nom_entreprise }}</h3>
                            <p class="text-primary-600 dark:text-primary-400 mt-2 text-sm">
                                {{ $sponsor->desc_ }}
                            </p>
                            <a href="{{ $sponsor->url_site }}" target="_blank" class="mt-4 inline-block px-4 py-2 bg-accent-400 text-primary-900 rounded-md hover:bg-accent-500 transition font-medium text-sm">
                                Visiter le site
                            </a>
                        </div>
                    </div>
                @empty
                    <p class="text-primary-600 dark:text-primary-400 col-span-full text-center text-lg">
                        Aucun sponsor pour cette édition pour le moment.
                    </p>
                @endforelse
            </div>

            <!-- Section Avis -->
            @if(isset($festival) && ($festival->avis->count() > 0 || $festival->estTermine()))
            <div class="mt-20 border-t pt-10 border-primary-200 dark:border-primary-700" 
                 x-data="{
                    newReviews: [],
                    submitAvis() {
                        const form = document.getElementById('avis-form');
                        const formData = new FormData(form);
                        const messageDiv = document.getElementById('ajax-message');
                        const submitButton = form.querySelector('button[type=submit]');
                        
                        submitButton.disabled = true;
                        submitButton.innerHTML = 'Envoi en cours...';
                        messageDiv.classList.add('hidden');
                        
                        axios.post('{{ route('avis.store') }}', formData)
                            .then(response => {
                                // Succès
                                messageDiv.textContent = response.data.message;
                                messageDiv.className = 'mb-4 p-4 rounded-md text-sm font-semibold bg-green-100 text-green-700 block';
                                
                                // Reset du formulaire
                                form.reset();
                                if (window.fetchFestivalAvis) {
                                    window.fetchFestivalAvis();
                                }
                                
                            })
                            .catch(error => {
                                // Erreur
                                let errorMsg = 'Une erreur est survenue';
                                if (error.response && error.response.data && error.response.data.message) {
                                    errorMsg = error.response.data.message;
                                }
                                messageDiv.textContent = errorMsg;
                                messageDiv.className = 'mb-4 p-4 rounded-md text-sm font-semibold bg-red-100 text-red-700 block';
                            })
                            .finally(() => {
                                submitButton.disabled = false;
                                submitButton.innerHTML = `Envoyer l'avis`;
                            });
                    }
                 }"
            >
                <h2 class="text-4xl font-bold text-primary-800 dark:text-accent-100 text-center mb-12">
                    Avis des festivaliers
                </h2>

                <!-- Formulaire d'ajout d'avis -->
                @if($festival->estTermine())
                    @auth
                    <div class="max-w-2xl mx-auto bg-white dark:bg-primary-800 p-6 rounded-lg shadow-lg mb-12">
                        <h3 class="text-xl font-bold text-primary-800 dark:text-accent-100 mb-4">Laisser un avis</h3>
                        
                        <div id="ajax-message" class="hidden mb-4 p-4 rounded-md text-sm font-semibold"></div>

                        <form id="avis-form" @submit.prevent="submitAvis">
                            @csrf
                            <input type="hidden" name="festival_id" value="{{ $festival->Id_Festival }}">
                            
                            <div class="mb-4" x-data="{ rating: 0, hoverRating: 0 }">
                                <label class="block text-primary-700 dark:text-gray-300 font-bold mb-2">Note</label>
                                <input type="hidden" name="note" :value="rating" required>
                                <div class="flex items-center space-x-1" @mouseleave="hoverRating = 0">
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
                    <div class="text-center mb-12">
                        <p class="text-primary-600 dark:text-gray-300">Connectez-vous pour laisser un avis.</p>
                        <a href="{{ route('login') }}" class="text-accent-600 dark:text-accent-400 hover:underline">Se connecter</a>
                    </div>
                    @endauth
                @endif

                <div id="festival-avis-list" class="grid grid-cols-1 md:grid-cols-2 gap-8"></div>
                <p id="festival-avis-empty" class="text-primary-600 dark:text-primary-400 col-span-full text-center hidden">Aucun avis pour le moment.</p>
            </div>
            @endif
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

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            const avisList = document.getElementById('festival-avis-list');
            const avisEmpty = document.getElementById('festival-avis-empty');
            const festivalId = "{{ $festival->Id_Festival }}";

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

            function fetchFestivalAvis() {
                if (!avisList || !avisEmpty) return;
                fetch(`/api/festivals/${festivalId}/avis`)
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
                                <div class="bg-white dark:bg-primary-800 rounded-lg shadow p-6">
                                    <div class="flex justify-between items-start mb-2">
                                        <div>
                                            <span class="font-bold text-primary-800 dark:text-accent-100">${auteur}</span>
                                            <span class="text-sm text-gray-500 dark:text-gray-400 ml-2">${date}</span>
                                        </div>
                                        <div class="flex">
                                            ${stars}
                                        </div>
                                    </div>
                                    <p class="text-primary-600 dark:text-gray-300">${comm}</p>
                                </div>`;
                        }).join('');
                    })
                    .catch(console.error);
            }

            window.fetchFestivalAvis = fetchFestivalAvis;

            fetchFestivalAvis();
            setInterval(fetchFestivalAvis, 5000);
        });
    </script>
</body>
</html>