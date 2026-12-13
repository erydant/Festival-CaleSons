<!DOCTYPE html>
<html lang="{{ str_replace('_', '-', app()->getLocale()) }}">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Réserver une manifestation - {{ $manifestation->titre }} - {{ config('app.name', 'Festival Cale Sons') }}</title>
    @vite(['resources/css/app.css', 'resources/js/app.js'])
</head>

@php
    $appartenir = \App\Models\Appartenir::where('Id_Manifestation', $manifestation->Id_Manifestation)->first();
    $festivalId = $appartenir ? $appartenir->Id_Festival : null;
@endphp
<body class="font-sans antialiased bg-primary-800 dark:bg-primary-950 text-accent-50">
    <div class="container mx-auto p-8">
        @if ($festivalId)
            <a href="{{ route('festival.detail', ['id' => $festivalId]) }}"
                class="flex items-center mb-8 text-accent-100 hover:text-accent-300 transition">
                <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5 mr-2" fill="none" viewBox="0 0 24 24"
                    stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 19l-7-7 7-7" />
                </svg>
                Retour au festival
            </a>
        @endif

        <div class="bg-primary-700 dark:bg-primary-900 shadow-lg rounded-lg p-8 max-w-4xl mx-auto">
            <!-- Infos Manifestation avec Image -->
            <div class="flex items-center gap-8 mb-8">
                @if(!empty($manifestation->url_affiche))
                    <img src="{{ $manifestation->url_affiche }}" alt="Affiche de la manifestation" class="rounded-lg shadow-lg w-48 h-64 object-cover border-4 border-primary-700">
                @endif
                <div class="flex-grow">
                    <h1 class="text-4xl font-bold text-white mb-4">{{ $manifestation->titre }}</h1>
                    <p class="text-accent-200 text-lg mb-4">{{ $manifestation->resume }}</p>
                    @if ($manifestation->public_vise)
                        <p class="text-sm text-primary-300"><span class="font-bold">Public visé:</span> {{ $manifestation->public_vise }}</p>
                    @endif
                </div>
            </div>

            <div class="border-t border-primary-600 pt-6">
                <div class="tarif-item" data-price="{{ $manifestation->est_payante ? $manifestation->prix : 0 }}">
                    <div class="flex justify-between items-center mb-6">
                        <div>
                            <h3 class="text-2xl font-bold text-white">
                                {{ $manifestation->est_payante ? 'Tarif' : 'Quantité' }}
                            </h3>
                            @if ($manifestation->est_payante)
                                <p class="text-3xl font-bold text-accent-400">
                                    {{ number_format($manifestation->prix, 2, ',', ' ') }}€</p>
                            @endif
                        </div>
                        <div class="flex items-center">
                            <button
                                class="quantity-minus w-12 h-12 bg-primary-600 hover:bg-primary-500 rounded-full text-2xl font-bold transition">-</button>
                            <span class="quantity mx-4 text-3xl font-bold w-12 text-center">1</span>
                            <button
                                class="quantity-plus w-12 h-12 bg-accent-500 hover:bg-accent-600 rounded-full text-white text-2xl font-bold transition">+</button>
                        </div>
                    </div>
                </div>

                @if (!$manifestation->est_payante)
                    <p class="text-2xl font-bold text-accent-300 text-center my-6">Cette manifestation est gratuite.</p>
                @endif

                <form action="{{ route('checkout.manifestation', ['id' => $manifestation->Id_Manifestation]) }}" method="POST" class="mt-8">
                    @csrf
                    <input type="hidden" name="quantity" id="quantity_input" value="1">
                    <button type="submit" class="w-full bg-stone-300 hover:bg-stone-400 text-primary-900 font-bold py-4 px-6 rounded-lg text-xl transition">
                        Confirmer la réservation
                    </button>
                </form>
            </div>
        </div>
    </div>

    <script>
        document.addEventListener('DOMContentLoaded', function() {
            const tarifItem = document.querySelector('.tarif-item');
            if (!tarifItem) return;

            const quantityElement = tarifItem.querySelector('.quantity');
            const quantityInput = document.getElementById('quantity_input');
            const totalPriceBtn = document.getElementById('total-price-btn'); // Can be null
            const price = parseFloat(tarifItem.dataset.price);

            tarifItem.addEventListener('click', function(e) {
                let quantity = parseInt(quantityElement.textContent);
                if (e.target.classList.contains('quantity-plus')) {
                    if (quantity < 4) { // La vérification est ici
                        quantity++;
                    }
                } else if (e.target.classList.contains('quantity-minus') && quantity > 1) {
                    quantity--;
                }
                quantityElement.textContent = quantity;
                quantityInput.value = quantity;
                updateTotal();
            });

            function updateTotal() {
                if (totalPriceBtn) { // Only update if the price element exists
                    const quantity = parseInt(quantityElement.textContent);
                    const total = price * quantity;
                    totalPriceBtn.textContent = total.toFixed(2).replace('.', ',') + '€';
                }
            }

            // AJAX pour les places restantes
            const manifestId = "{{ $manifestation->Id_Manifestation }}";

            function fetchPlaces() {
                fetch(`/api/manifestations/${manifestId}/places`)
                    .then(response => response.json())
                    .then(data => {
                        if (data.total !== null) {
                            // Bloquer la réservation si complet
                            if (data.remaining <= 0) {
                                const btn = document.querySelector('button[type=submit]');
                                if (btn) {
                                    btn.disabled = true;
                                    btn.innerText = 'Complet';
                                    btn.classList.add('opacity-50', 'cursor-not-allowed');
                                }
                            }

                            // Bloquer l'ajout si quantité max atteinte
                            const currentQty = parseInt(quantityInput.value);
                            if (currentQty > data.remaining) {
                                quantityElement.textContent = data.remaining;
                                quantityInput.value = data.remaining;
                            }
                        }
                    })
                    .catch(console.error);
            }

            // Charger immédiatement puis toutes les 5 secondes
            fetchPlaces();
            setInterval(fetchPlaces, 5000);
        });
    </script>
</body>

</html>
