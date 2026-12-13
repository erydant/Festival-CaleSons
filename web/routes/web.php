<?php

use App\Http\Controllers\AvisController;
use App\Http\Controllers\FestivalController;
use App\Http\Controllers\GarageController;
use App\Http\Controllers\ManifestationController;
use App\Http\Controllers\PaymentController;
use App\Http\Controllers\ProfileController;
use App\Http\Controllers\ReservationController;
use App\Models\Actualiter;
use App\Models\Festival;
use App\Models\Reservation;
use App\Models\User;
use Carbon\Carbon;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\Route;

// ============================================================================
// PUBLIC ROUTES
// ============================================================================

// Homepage
Route::get('/', function () {
    $festivals = Festival::where('date_fin', '>=', now())
        ->orderBy('date_debut', 'asc')
        ->get();
    $actualites = Actualiter::where('created_at', '>=', now()->subWeek())
        ->orderByDesc('created_at')
        ->paginate(5);
    return view('accueil', [
        'festivals' => $festivals,
        'actualites' => $actualites
    ]);
});

Route::view('/cgu', 'cgu')->name('cgu');

// Festival routes
Route::get('/festivals', [FestivalController::class, 'list']);
Route::get('/festivals/{id}', [FestivalController::class, 'detail'])->name('festival.detail');
Route::get('/festivals/{id}/planning', [FestivalController::class, 'planning'])->name('festival.planning');
Route::get('/api/festivals/{id}/avis', [FestivalController::class, 'getAvis']);

// Manifestation routes
Route::get('/manifestations/{id}', [ManifestationController::class, 'detailManif']);
Route::get('/api/manifestations/{id}/avis', [ManifestationController::class, 'getAvis']);
Route::get('/api/manifestations/{id}/places', [ManifestationController::class, 'getPlaces']);

// Ticket validation (public, UUID-based for security)
Route::get('/validate-ticket/{uuid}', [ReservationController::class, 'validateTicket'])->name('ticket.validate');
Route::post('/validate-ticket/{uuid}', [ReservationController::class, 'processValidation'])
    ->middleware('throttle:5,1')
    ->name('ticket.process_validation');

// File upload to Garage
Route::get('/upload', [GarageController::class, 'index'])->name('upload.index');
Route::post('/upload', [GarageController::class, 'store'])->name('upload.store');
Route::delete('/upload/{filename}', [GarageController::class, 'delete'])->name('upload.delete');
Route::get('/view/{filename}', [GarageController::class, 'view'])->name('upload.view');
Route::get('/download/{filename}', [GarageController::class, 'download'])->name('upload.download');

// ============================================================================
// AUTHENTICATED ROUTES
// ============================================================================

Route::middleware('auth')->group(function () {
    // Dashboard
    Route::get('/dashboard', function () {
        $user = Auth::user();

        $upcomingReservations = Reservation::where('Id_Utilisateur', $user->Id_Utilisateur)
                                        ->whereNotNull('id_festival')
                                        ->whereNull('Id_Manifestation')
                                        ->whereHas('festival', function ($query) {
                                            $query->where('date_fin', '>=', Carbon::today());
                                        })
                                        ->with('festival')
                                        ->get()
                                        ->groupBy('id_festival');

        $pastReservations = Reservation::where('Id_Utilisateur', $user->Id_Utilisateur)
                                  ->whereNotNull('id_festival')
                                  ->whereNull('Id_Manifestation')
                                  ->whereHas('festival', function ($query) {
                                      $query->where('date_fin', '<', Carbon::today());
                                  })
                                  ->with('festival')
                                  ->get()
                                  ->groupBy('id_festival');

        return view('dashboard', [
            'upcomingReservations' => $upcomingReservations,
            'pastReservations' => $pastReservations
        ]);
    })->name('dashboard');

    // Reservations
    Route::get('/reserver/{id}', [FestivalController::class, 'reserver'])->name('reserver_festival');
    Route::get('/manifestations/{id}/reserver', [ManifestationController::class, 'showReservationPage'])->name('reserver_manifestation');
    Route::post('/checkout/festival/{id}', [PaymentController::class, 'checkoutFestival'])->name('checkout.festival');
    Route::post('/checkout/manifestation/{id}', [PaymentController::class, 'checkoutManifestation'])->name('checkout.manifestation');

    // Tickets
    Route::get('/tickets/{id}/download', [ReservationController::class, 'downloadTicket'])->name('ticket.download');
    Route::get('/my-tickets/{id}/{type?}', [ReservationController::class, 'showTickets'])->name('tickets.show');

    // Payment
    Route::get('/payment/success', [PaymentController::class, 'success'])->name('payment.success');
    Route::get('/payment/cancel', [PaymentController::class, 'cancel'])->name('payment.cancel');
    Route::post('/reservation/{id}/cancel', [PaymentController::class, 'cancelReservation'])->name('reservation.cancel');

    // Avis (reviews)
    Route::post('/avis', [AvisController::class, 'store'])->name('avis.store');

    // Sponsor code validation
    Route::post('/api/festivals/{id}/sponsor/validate', [FestivalController::class, 'validateSponsorCode'])->name('festival.sponsor.validate');

    // Profile
    Route::get('/profile', [ProfileController::class, 'edit'])->name('profile.edit');
    Route::patch('/profile', [ProfileController::class, 'update'])->name('profile.update');
    Route::delete('/profile', [ProfileController::class, 'destroy'])->name('profile.destroy');
});

require __DIR__.'/auth.php';