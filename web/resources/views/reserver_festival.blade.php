<!DOCTYPE html>
<html lang="{{ str_replace('_', '-', app()->getLocale()) }}">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Réserver un festival - {{ $festival->theme }} - {{ config('app.name', 'Festival Cale Sons') }}</title>
    @vite(['resources/css/app.css', 'resources/js/app.js'])
</head>
<body class="font-sans antialiased bg-primary-800 dark:bg-primary-950 text-accent-50">
    <div class="container mx-auto p-8 relative pb-32"> <!-- Marge basse pour le footer -->

        <!-- Entête -->
        <a href="{{ url('/') }}" class="flex items-center mb-8 text-accent-100 hover:text-accent-300 transition">
            <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5 mr-2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 19l-7-7 7-7" />
            </svg>
            Retour
        </a>
        <h2 class="text-4xl font-bold text-white mb-6">Sélectionnez vos tarifs</h2>
        
        <!-- Bannière Promo -->
        <div class="bg-accent-800 bg-opacity-50 border-l-4 border-accent-500 text-accent-100 p-4 mb-2 flex justify-between items-center rounded-r-lg">
            <p id="promo-text" class="flex-grow">Ajoutez votre code sponsor pour offrir une place</p>
            <div id="promo-form" class="hidden w-full flex items-center gap-4">
                <input type="text" id="sponsor-code-input" placeholder="Entrez votre code sponsor" class="bg-primary-700 border border-primary-600 rounded-lg p-2 w-full focus:ring-accent-500 focus:border-accent-500 text-white">
                <button type="button" id="apply-sponsor-btn" class="bg-accent-500 hover:bg-accent-600 text-white font-bold py-2 px-6 rounded-lg transition">Valider</button>
            </div>
            <button id="add-promo-btn" type="button" class="bg-primary-900 hover:bg-black text-white font-bold py-2 px-6 rounded-lg transition flex-shrink-0">Ajouter</button>
        </div>
        <p id="sponsor-status" class="mb-8 text-sm min-h-[20px] text-accent-100"></p>

        @if (session('error'))
            <div class="bg-red-900/30 border border-red-700 text-red-200 px-4 py-3 rounded relative mb-6" role="alert">
                <span class="block sm:inline">{{ session('error') }}</span>
            </div>
        @endif

        <!-- Section des Tarifs -->
        <div id="tarifs-container" class="space-y-2">
            @foreach($tarifs as $tarif)
            <div class="flex justify-between items-center py-4 border-b border-primary-700 tarif-item" data-price="{{ $tarif['prix'] }}">
                <div>
                    <h3 class="text-xl font-bold text-white">{{ $tarif['libelle'] }}</h3>
                </div>
                <div class="flex items-center">
                    <p class="text-xl font-bold mr-6 text-white">{{ number_format($tarif['prix'], 2, ',', ' ') }}€</p>
                    <div class="flex items-center">
                        <button type="button" class="quantity-minus w-10 h-10 bg-primary-700 hover:bg-primary-600 rounded-full text-xl font-bold transition">-</button>
                        <span class="quantity mx-4 text-2xl font-bold w-8 text-center">0</span>
                        <button type="button" class="quantity-plus w-10 h-10 bg-accent-500 hover:bg-accent-600 rounded-full text-white text-xl font-bold transition">+</button>
                    </div>
                </div>
            </div>
            @endforeach
            <div class="flex justify-between items-center py-4 border-b border-primary-700 tarif-item sponsor-item opacity-50" data-price="0" data-enabled="false">
                <div>
                    <h3 class="text-xl font-bold text-white">Place sponsor (offerte)</h3>
                    <p class="text-sm text-primary-300">Disponible avec un code sponsor</p>
                </div>
                <div class="flex items-center">
                    <p class="text-xl font-bold mr-6 text-white">0,00€</p>
                    <div class="flex items-center">
                        <button type="button" class="quantity-minus w-10 h-10 bg-primary-700 rounded-full text-xl font-bold transition cursor-not-allowed" disabled>-</button>
                        <span class="quantity mx-4 text-2xl font-bold w-8 text-center">0</span>
                        <button type="button" class="quantity-plus w-10 h-10 bg-primary-700 rounded-full text-white text-xl font-bold transition cursor-not-allowed" disabled>+</button>
                    </div>
                </div>
            </div>
        </div>

        <!-- Carte d'information du Festival -->
        <div class="mt-12">
            <div class="flex items-center gap-8">
                @if(!empty($festival->url_logo))
                    <img src="{{ $festival->url_logo }}" alt="Affiche du festival" class="rounded-full shadow-lg w-36 h-36 border-4 border-primary-700 object-cover">
                @endif
                <div>
                    <h1 class="text-4xl font-bold text-white">{{ $festival->theme }}</h1>
                    <div class="bg-black rounded-lg p-4 mt-4 inline-block">
                        <div class="flex justify-between items-center text-accent-100 gap-8">
                            <div>
                                <p class="font-bold text-lg">Du {{ $festival->date_debut->format('d/m') }} au {{ (new \Carbon\Carbon($festival->date_fin))->format('d/m/Y') }}</p>
                                <p class="text-sm text-primary-400">Heure à définir</p>
                            </div>
                            <div class="text-right border-l border-primary-700 pl-8">
                                <p id="place-count" class="font-bold text-2xl">0</p>
                                <p class="text-sm text-primary-400">PLACE(S)</p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Footer de paiement avec FORMULAIRE -->
    <form id="festival-checkout-form" action="{{ route('checkout.festival', ['id' => $festival->Id_Festival]) }}" method="POST" data-festival-id="{{ $festival->Id_Festival }}">
        @csrf
        <input type="hidden" name="quantities[plein]" id="quantity-plein" value="0">
        <input type="hidden" name="quantities[etudiant]" id="quantity-etudiant" value="0">
        <input type="hidden" name="quantities[enfant]" id="quantity-enfant" value="0">
        <input type="hidden" name="quantities[sponsor]" id="quantity-sponsor" value="0">
        <input type="hidden" name="sponsor_code" id="sponsor-code-hidden" value="">
        
        <footer class="fixed bottom-0 left-0 right-0 bg-accent-600 p-4 flex justify-between items-center shadow-lg">
            <div class="container mx-auto flex justify-between items-center">
                <div>
                    <p class="text-xl font-bold text-primary-900">Total à régler</p>
                    <p id="total-price" class="text-4xl font-bold text-white">0,00€</p>
                </div>
                <div class="text-center">
                    <p id="tarifs-restants" class="text-xl font-bold text-white">0 tarif restant à sélectionner</p>
                </div>
                <button type="submit" class="bg-primary-800 hover:bg-primary-900 text-white font-bold py-3 px-12 rounded-lg text-lg transition">
                    Valider
                </button>
            </div>
        </footer>
    </form>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            const tarifsContainer = document.getElementById('tarifs-container');
            const totalPriceElement = document.getElementById('total-price');
            const tarifsRestantsElement = document.getElementById('tarifs-restants');
            const placeCountElement = document.getElementById('place-count');
            const addPromoBtn = document.getElementById('add-promo-btn');
            const promoForm = document.getElementById('promo-form');
            const promoText = document.getElementById('promo-text');
            const applySponsorBtn = document.getElementById('apply-sponsor-btn');
            const sponsorCodeInput = document.getElementById('sponsor-code-input');
            const sponsorCodeHidden = document.getElementById('sponsor-code-hidden');
            const sponsorItem = document.querySelector('.sponsor-item');
            const sponsorStatus = document.getElementById('sponsor-status');
            const csrfTokenEl = document.querySelector('input[name="_token"]');
            const csrfToken = csrfTokenEl ? csrfTokenEl.value : '';
            const checkoutForm = document.getElementById('festival-checkout-form');
            const festivalId = parseInt(checkoutForm.getAttribute('data-festival-id'), 10);

            if (!tarifsContainer || !totalPriceElement || !tarifsRestantsElement || !placeCountElement || !checkoutForm) {
                return;
            }

            if (addPromoBtn && promoForm && promoText) {
                addPromoBtn.addEventListener('click', function() {
                    promoText.classList.add('hidden');
                    addPromoBtn.classList.add('hidden');
                    promoForm.classList.remove('hidden');
                });
            }

            if (applySponsorBtn && sponsorCodeInput && sponsorCodeHidden && sponsorItem && sponsorStatus) {
                applySponsorBtn.addEventListener('click', async function () {
                const code = (sponsorCodeInput.value || '').trim();
                sponsorCodeHidden.value = code;

                if (code.length === 0) {
                    sponsorStatus.textContent = 'Veuillez saisir un code sponsor.';
                    sponsorStatus.classList.remove('text-accent-100');
                    sponsorStatus.classList.add('text-red-300');
                    return;
                }

                sponsorStatus.textContent = 'Vérification du code...';
                sponsorStatus.classList.remove('text-red-300');
                sponsorStatus.classList.add('text-accent-100');

                try {
                    if (!csrfToken) {
                        sponsorStatus.textContent = 'Jeton CSRF manquant. Actualisez la page.';
                        sponsorStatus.classList.remove('text-accent-100');
                        sponsorStatus.classList.add('text-red-300');
                        return;
                    }
                    const response = await fetch(`/api/festivals/${festivalId}/sponsor/validate`, {
                        method: 'POST',
                        headers: {
                            'Content-Type': 'application/json',
                            'X-CSRF-TOKEN': csrfToken,
                            'Accept': 'application/json'
                        },
                        body: JSON.stringify({ code })
                    });

                    let data = {};
                    const contentType = response.headers.get('content-type') || '';
                    if (contentType.includes('application/json')) {
                        data = await response.json();
                    }

                    if (!response.ok || !data.valid) {
                        sponsorStatus.textContent = data.message || 'Code sponsor invalide.';
                        sponsorStatus.classList.remove('text-accent-100');
                        sponsorStatus.classList.add('text-red-300');

                        sponsorItem.dataset.enabled = 'false';
                        sponsorItem.classList.add('opacity-50');
                        sponsorItem.querySelectorAll('button').forEach(btn => {
                            btn.disabled = true;
                            btn.classList.add('cursor-not-allowed', 'bg-primary-700');
                            btn.classList.remove('bg-accent-500', 'hover:bg-accent-600');
                        });
                        sponsorItem.querySelector('.quantity').textContent = '0';
                        updateTotal();
                        return;
                    }

                    promoForm.classList.add('hidden');
                    promoText.textContent = `Code sponsor appliqué : ${code}`;
                    promoText.classList.remove('hidden');
                    addPromoBtn.classList.remove('hidden');

                    sponsorStatus.textContent = data.message || 'Code sponsor valide.';
                    sponsorStatus.classList.remove('text-red-300');
                    sponsorStatus.classList.add('text-green-300');

                    sponsorItem.dataset.enabled = 'true';
                    sponsorItem.classList.remove('opacity-50');
                    sponsorItem.querySelectorAll('button').forEach(btn => {
                        btn.disabled = false;
                        btn.classList.remove('cursor-not-allowed', 'bg-primary-700');
                        btn.classList.add('bg-accent-500', 'hover:bg-accent-600');
                    });

                    const sponsorQtyEl = sponsorItem.querySelector('.quantity');
                    if (parseInt(sponsorQtyEl.textContent) === 0) {
                        let totalQuantity = 0;
                        document.querySelectorAll('.quantity').forEach(el => {
                            totalQuantity += parseInt(el.textContent);
                        });

                        if (totalQuantity < 4) {
                            sponsorQtyEl.textContent = '1';
                            updateTotal();
                        }
                    }
                } catch (error) {
                    sponsorStatus.textContent = 'Erreur réseau. Réessayez.';
                    sponsorStatus.classList.remove('text-accent-100');
                    sponsorStatus.classList.add('text-red-300');
                }
                });
            }

            tarifsContainer.addEventListener('click', function (e) {
                const target = e.target;
                const tarifItem = target.closest('.tarif-item');
                if (!tarifItem) return;

                if (tarifItem.classList.contains('sponsor-item') && tarifItem.dataset.enabled !== 'true') {
                    return;
                }

                const quantityElement = tarifItem.querySelector('.quantity');
                let quantity = parseInt(quantityElement.textContent);

                let totalQuantity = 0;
                document.querySelectorAll('.quantity').forEach(el => {
                    totalQuantity += parseInt(el.textContent);
                });

                if (target.classList.contains('quantity-plus')) {
                    if (totalQuantity < 4) {
                        if (tarifItem.classList.contains('sponsor-item') && quantity >= 1) {
                            return;
                        }
                        quantity++;
                    }
                } else if (target.classList.contains('quantity-minus') && quantity > 0) {
                    quantity--;
                }

                quantityElement.textContent = quantity;
                updateTotal();
            });

            function updateTotal() {
                let total = 0;
                let totalQuantity = 0;
                const tarifItems = document.querySelectorAll('.tarif-item');
                
                tarifItems.forEach((item, index) => {
                    const price = parseFloat(item.dataset.price);
                    const quantity = parseInt(item.querySelector('.quantity').textContent);
                    total += price * quantity;
                    totalQuantity += quantity;
                    
                    // Mettre à jour les inputs cachés
                    if (index === 0) document.getElementById('quantity-plein').value = quantity;
                    if (index === 1) document.getElementById('quantity-etudiant').value = quantity;
                    if (index === 2) document.getElementById('quantity-enfant').value = quantity;
                    if (item.classList.contains('sponsor-item')) {
                        document.getElementById('quantity-sponsor').value = quantity;
                    }
                });

                totalPriceElement.textContent = total.toFixed(2).replace('.', ',') + '€';
                placeCountElement.textContent = totalQuantity;

                if (totalQuantity === 0) {
                    tarifsRestantsElement.textContent = `0 tarif restant à sélectionner`;
                } else {
                    tarifsRestantsElement.textContent = `${totalQuantity} tarif(s) sélectionné(s)`;
                }
            }

            checkoutForm.addEventListener('submit', function () {
                updateTotal();
            });
        });
    </script>
</body>
</html>
