<?php

namespace App\Http\Middleware;

use Closure;
use Illuminate\Http\Request;
use Symfony\Component\HttpFoundation\Response;

class CheckFirstConnection
{
    /**
     * Handle an incoming request.
     *
     * @param  \Closure(\Illuminate\Http\Request): (\Symfony\Component\HttpFoundation\Response)  $next
     */
    public function handle(Request $request, Closure $next): Response
    {
        // Vérifier que l'utilisateur est authentifié
        if (auth()->check()) {
            $user = auth()->user();
            
            // Si isFirstConnection = 0, rediriger vers la page de changement de mot de passe
            // Sauf si on est déjà sur la route de changement de mot de passe
            if ($user->isFirstConnection === 0 && !$request->routeIs('password.change-first')) {
                return redirect()->route('password.change-first')
                    ->with('warning', 'Vous devez modifier votre mot de passe avant de continuer.');
            }
        }

        return $next($request);
    }
}
