<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Partenariat extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Partenariat';
    protected $primaryKey = 'Id_Partenariat';
    public $timestamps = false;

    protected $fillable = [
        'Id_Sponsor',
        'Id_Festival',
        'Id_Niveau',
        'montant_contribution',
        'quota_places_offertes',
        'places_utilisees',
        'date_signature',
    ];

    public function sponsor()
    {
        return $this->belongsTo(Sponsor::class, 'Id_Sponsor', 'Id_Sponsor');
    }

    public function festival()
    {
        return $this->belongsTo(Festival::class, 'Id_Festival', 'Id_Festival');
    }

    public function niveau()
    {
        return $this->belongsTo(Niveau::class, 'Id_Niveau', 'Id_Niveau');
    }

    public function reservations()
    {
        return $this->hasMany(Reservation::class, 'Id_Partenariat', 'Id_Partenariat');
    }
}
