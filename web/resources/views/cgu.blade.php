<!DOCTYPE html>
<html lang="fr">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Conditions Générales d’Utilisation - Festival Cale Sons</title>
    @vite(['resources/css/app.css', 'resources/js/app.js'])
</head>
<body class="font-sans antialiased bg-primary-50 dark:bg-primary-900 text-primary-900 dark:text-gray-100">
    <div class="min-h-screen">
        <header class="bg-primary-800 dark:bg-primary-950 py-8 px-6">
            <div class="max-w-5xl mx-auto">
                <a href="/" class="text-accent-200 hover:text-accent-100">← Retour à l’accueil</a>
                <h1 class="text-3xl md:text-4xl font-bold text-white mt-4">Conditions Générales d’Utilisation (CGU)</h1>
                <p class="text-accent-200 mt-2">Mise à jour : {{ date('d/m/Y') }}</p>
            </div>
        </header>

        <main class="max-w-5xl mx-auto px-6 py-10 space-y-8">
            <section>
                <h2 class="text-xl font-bold mb-2">1. Objet</h2>
                <p class="text-gray-700 dark:text-gray-300">
                    Les présentes CGU encadrent l’accès et l’utilisation du site Festival Cale Sons et de ses services de
                    réservation en ligne (festivals et manifestations).
                </p>
            </section>

            <section>
                <h2 class="text-xl font-bold mb-2">2. Accès au service</h2>
                <p class="text-gray-700 dark:text-gray-300">
                    L’accès au site est libre. Certaines fonctionnalités (réservation, téléchargement de billets) nécessitent
                    une authentification. L’utilisateur s’engage à fournir des informations exactes.
                </p>
            </section>

            <section>
                <h2 class="text-xl font-bold mb-2">3. Compte utilisateur</h2>
                <p class="text-gray-700 dark:text-gray-300">
                    L’utilisateur est responsable de la confidentialité de ses identifiants et de toute activité réalisée via
                    son compte.
                </p>
            </section>

            <section>
                <h2 class="text-xl font-bold mb-2">4. Réservations et billets</h2>
                <p class="text-gray-700 dark:text-gray-300">
                    Les billets sont nominatifs et peuvent être soumis à des contrôles. Un billet annulé ne peut pas être
                    téléchargé ni scanné. La disponibilité des places est limitée par la jauge.
                </p>
            </section>

            <section>
                <h2 class="text-xl font-bold mb-2">5. Annulation</h2>
                <p class="text-gray-700 dark:text-gray-300">
                    Toute annulation confirmée invalide le billet correspondant.
                </p>
                <ul class="list-disc pl-6 mt-3 text-gray-700 dark:text-gray-300 space-y-1">
                    <li>Plus de 48h avant l’événement : remboursement de 95% (5% de frais).</li>
                    <li>Moins de 48h avant l’événement : remboursement dégressif linéaire jusqu’à 0% à l’heure de début.</li>
                    <li>Événement passé : annulation impossible.</li>
                </ul>
            </section>

            <section>
                <h2 class="text-xl font-bold mb-2">6. Paiement</h2>
                <p class="text-gray-700 dark:text-gray-300">
                    Les paiements sont traités via un prestataire sécurisé. En cas d’échec, la réservation n’est pas finalisée.
                </p>
            </section>

            <section>
                <h2 class="text-xl font-bold mb-2">7. Responsabilité</h2>
                <p class="text-gray-700 dark:text-gray-300">
                    Le service est fourni « en l’état ». L’éditeur ne saurait être tenu responsable des indisponibilités
                    temporaires ou des dommages indirects.
                </p>
            </section>

            <section>
                <h2 class="text-xl font-bold mb-2">8. Données personnelles</h2>
                <p class="text-gray-700 dark:text-gray-300">
                    Les données personnelles sont traitées conformément à la réglementation applicable. L’utilisateur peut
                    exercer ses droits en contactant l’organisateur.
                </p>
            </section>

            <section>
                <h2 class="text-xl font-bold mb-2">9. Modification des CGU</h2>
                <p class="text-gray-700 dark:text-gray-300">
                    Les CGU peuvent être mises à jour. La date de mise à jour figure en en-tête.
                </p>
            </section>
        </main>

        <footer class="bg-primary-800 dark:bg-primary-950 py-8 px-6">
            <div class="max-w-5xl mx-auto text-center text-accent-100">
                © {{ date('Y') }} Festival Cale Sons. Tous droits réservés.
            </div>
        </footer>
    </div>
</body>
</html>
