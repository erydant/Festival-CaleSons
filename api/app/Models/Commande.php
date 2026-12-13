<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Commande extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Commande';
    protected $primaryKey = 'Id_Commande';
    public $timestamps = false;

    protected $fillable = [
        'Id_Utilisateur',
        'date_achat',
        'montant_total',
    ];

    public function utilisateur()
    {
        return $this->belongsTo(Utilisateur::class, 'Id_Utilisateur', 'Id_Utilisateur');
    }

    public function reservations()
    {
        return $this->belongsToMany(Reservation::class, 'Commande_Reservation', 'Id_Commande', 'Id_Reservation');
    }
}
