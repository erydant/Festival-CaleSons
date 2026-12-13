<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Festival extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Festival';
    protected $primaryKey = 'Id_Festival';
    public $timestamps = false;

    protected $fillable = [
        'annee',
        'theme',
        'adresse',
        'date_debut',
        'date_fin',
        'statut',
    ];

    public function manifestations()
    {
        return $this->belongsToMany(Manifestation::class, 'Appartenir', 'Id_Festival', 'Id_Manifestation');
    }

    public function staff()
    {
        return $this->belongsToMany(Staff::class, 'Creer', 'Id_Festival', 'Id_Staff');
    }

    public function partenariats()
    {
        return $this->hasMany(Partenariat::class, 'Id_Festival', 'Id_Festival');
    }

    public function reservations()
    {
        return $this->hasMany(Reservation::class, 'Id_Festival', 'Id_Festival');
    }

    public function avis()
    {
        return $this->hasMany(Avis::class, 'Id_Festival', 'Id_Festival');
    }
}
