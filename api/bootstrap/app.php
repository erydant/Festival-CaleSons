<?php

use Illuminate\Foundation\Application;
use Illuminate\Foundation\Configuration\Exceptions;
use Illuminate\Foundation\Configuration\Middleware;
use Illuminate\Database\QueryException;
use Throwable;

return Application::configure(basePath: dirname(__DIR__))
    ->withRouting(
        web: __DIR__.'/../routes/web.php',
        api: __DIR__.'/../routes/api.php',
        commands: __DIR__.'/../routes/console.php',
        health: '/up',
    )
    ->withMiddleware(function (Middleware $middleware): void {
        //
    })
    ->withExceptions(function (Exceptions $exceptions): void {
        $exceptions->render(function (Throwable $exception) {
            // Erreur de connexion à la base de données
            if ($exception instanceof QueryException) {
                return response()->json([
                    'success' => false,
                    'error' => 'Erreur de base de données',
                    'message' => 'Une erreur s\'est produite lors de la requête à la base de données',
                ], 500);
            }

            // Autres exceptions - version simple sans trace
            return response()->json([
                'success' => false,
                'error' => class_basename($exception),
                'message' => $exception->getMessage() ?: 'Une erreur s\'est produite',
                'timestamp' => now()->toIso8601String(),
            ], 500);
        });
    })->create();
