<x-guest-layout>
    <x-slot name="title">Modifier votre mot de passe</x-slot>
    
    <!-- Alert Message -->
    <div class="mb-4 p-4 bg-blue-50 border border-blue-200 rounded-lg">
        <p class="text-blue-700 text-sm">
            <strong>Important :</strong> Vous devez modifier votre mot de passe avant d'accéder à la plateforme. 
            Utilisez les identifiants qui vous ont été fournis lors de votre inscription.
        </p>
    </div>

    <!-- Validation Errors -->
    <x-auth-session-status class="mb-4" :status="session('status')" />

    <form method="POST" action="{{ route('password.change-first-update') }}">
        @csrf

        <div>
            <x-input-label for="password" :value="__('Nouveau mot de passe')" />
            <x-text-input 
                id="password" 
                class="block mt-1 w-full"
                type="password"
                name="password"
                required 
                autocomplete="new-password" 
                placeholder="Entrez votre nouveau mot de passe"
            />
            <x-input-error :messages="$errors->get('password')" class="mt-2" />
            <p class="text-xs text-gray-500 mt-1">
                Minimum 8 caractères : au moins une majuscule, une minuscule, un chiffre et un caractère spécial (!@#$%^&*)
            </p>
        </div>

        <div class="mt-4">
            <x-input-label for="password_confirmation" :value="__('Confirmer le mot de passe')" />
            <x-text-input 
                id="password_confirmation" 
                class="block mt-1 w-full"
                type="password"
                name="password_confirmation"
                required 
                autocomplete="new-password"
                placeholder="Confirmez votre nouveau mot de passe"
            />
            <x-input-error :messages="$errors->get('password_confirmation')" class="mt-2" />
        </div>

        <div class="mt-6">
            <x-primary-button class="w-full justify-center">
                {{ __('Valider le changement') }}
            </x-primary-button>
        </div>

        <div class="mt-4 text-center">
            <form method="POST" action="{{ route('logout') }}" style="display: inline;">
                @csrf
                <button type="submit" class="text-sm text-gray-600 hover:text-gray-900 underline">
                    Se déconnecter
                </button>
            </form>
        </div>
    </form>
</x-guest-layout>
