<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Reservation extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Reservation';
    protected $primaryKey = 'Id_Reservation';
    public $timestamps = false;

    protected $fillable = [
        'Id_Utilisateur',
        'Id_Manifestation',
        'id_festival',
        'date_reservation',
        'mode_obtention',
        'qr_code',
        'prix_payer',
        'date_utilisation',
        'Id_Statut',
        'stripe_payment_id',
    ];

    public function utilisateur()
    {
        return $this->belongsTo(Utilisateur::class, 'Id_Utilisateur', 'Id_Utilisateur');
    }

    public function manifestation()
    {
        return $this->belongsTo(Manifestation::class, 'Id_Manifestation', 'Id_Manifestation');
    }

    public function festival()
    {
        return $this->belongsTo(Festival::class, 'Id_Festival', 'Id_Festival');
    }

    public function partenariat()
    {
        return $this->belongsTo(Partenariat::class, 'Id_Partenariat', 'Id_Partenariat');
    }

    public function validation_entree()
    {
        return $this->hasOne(ValidationEntree::class, 'Id_Reservation', 'Id_Reservation');
    }

    public function commandes()
    {
        return $this->belongsToMany(Commande::class, 'Commande_Reservation', 'Id_Reservation', 'Id_Commande');
    }

    public function statut()
    {
        return $this->belongsTo(Statut::class, 'Id_Statut', 'Id_Statut');
    }
}
