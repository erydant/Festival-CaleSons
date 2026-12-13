<?php

namespace App\Http\Controllers\Auth;

use App\Http\Controllers\Controller;
use App\Http\Requests\Auth\LoginRequest;
use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\Log;
use Illuminate\View\View;

class AuthenticatedSessionController extends Controller
{
    /**
     * Display the login view.
     */
    public function create(): View
    {
        return view('auth.login');
    }

    /**
     * Handle an incoming authentication request.
     */
    public function store(LoginRequest $request): RedirectResponse
    {
        $request->authenticate();

        $request->session()->regenerate();

        // Vérifier si c'est la première connexion
        $user = Auth::user();
        
        Log::info('Authentification réussie', [
            'user_id' => $user?->Id_Utilisateur,
            'email' => $user?->email,
            'is_first_connection' => $user?->isFirstConnection
        ]);

        if ($user && !$user->isFirstConnection) {
            Log::info('Redirection vers changement de mot de passe (première connexion)', [
                'user_id' => $user->Id_Utilisateur
            ]);
            return redirect()->route('password.change-first');
        }

        return redirect()->intended(route('dashboard', absolute: false));
    }

    /**
     * Destroy an authenticated session.
     */
    public function destroy(Request $request): RedirectResponse
    {
        $user = Auth::user();
        
        Log::info('Déconnexion utilisateur', [
            'user_id' => $user?->Id_Utilisateur,
            'email' => $user?->email
        ]);

        Auth::guard('web')->logout();

        $request->session()->invalidate();

        $request->session()->regenerateToken();

        return redirect('/');
    }
}
