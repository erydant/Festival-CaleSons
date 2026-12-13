<?php

namespace App\Http\Controllers\Auth;

use App\Http\Controllers\Controller;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Hash;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\Log;
use Illuminate\Validation\Rules\Password;

class ChangeFirstPasswordController extends Controller
{
    /**
     * Afficher la page de changement de mot de passe forcé.
     */
    public function show()
    {
        Log::info('Accès à la page de changement du premiers mot de passe', [
            'user_id' => Auth::id()
        ]);

        return view('auth.change-first-password');
    }

    /**
     * Mettre à jour le mot de passe et marquer la première connexion comme effectuée.
     */
    public function update(Request $request)
    {
        Log::info('Tentative de changement du premier mot de passe', [
            'user_id' => Auth::id()
        ]);

        $validated = $request->validate([
            'password' => [
                'required', 
                'confirmed',
                'min:8',
                'regex:/[a-z]/',      // Au moins une minuscule
                'regex:/[A-Z]/',      // Au moins une majuscule
                'regex:/[0-9]/',      // Au moins un chiffre
                'regex:/[!@#$%^&*]/', // Au moins un caractère spécial
            ],
        ], [
            'password.required' => 'Le mot de passe est requis.',
            'password.confirmed' => 'Les mots de passe ne correspondent pas.',
            'password.min' => 'Le mot de passe doit contenir au minimum 8 caractères.',
            'password.regex' => 'Le mot de passe doit contenir au moins une majuscule, une minuscule, un chiffre et un caractère spécial (!@#$%^&*).',
        ]);

        $user = auth()->user();
        
        // Mettre à jour le mot de passe
        $user->mdp = Hash::make($validated['password']);
        
        // Marquer que la première connexion a été effectuée
        $user->isFirstConnection = 1;
        
        $user->save();

        Log::info('Mot de passe premier changé avec succès', [
            'user_id' => $user->Id_Utilisateur
        ]);

        return redirect('/')->with('success', 'Votre mot de passe a été modifié avec succès.');
    }
}
