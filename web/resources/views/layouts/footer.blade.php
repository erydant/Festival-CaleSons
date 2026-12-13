<footer class="bg-primary-800 dark:bg-primary-950 py-12 px-6">
    <div class="max-w-7xl mx-auto text-center">
        <div class="flex justify-center mb-6">
            <img src="{{ asset('image/logopetit.png') }}" alt="Logo" class="h-16 w-auto" />
        </div>
        <p class="text-accent-100 mb-4">
            © {{ date('Y') }} Festival Cale Sons. Tous droits réservés.
        </p>
        <p class="text-accent-200 text-sm mb-2">
            <a href="{{ route('cgu') }}" class="hover:text-accent-100 underline">Conditions Générales d’Utilisation</a>
        </p>
        <p class="text-accent-300 text-sm">
            Réservez vos places pour les prochaines éditions du festival.
        </p>
    </div>
</footer>