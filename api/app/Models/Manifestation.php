<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Manifestation extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Manifestation';
    protected $primaryKey = 'Id_Manifestation';
    public $timestamps = false;

    protected $fillable = [
        'titre',
        'resume',
        'url_affiche',
        'public_vise',
        'jauge_max',
        'est_payante',
        'prix',
    ];

    // Relations with Festival
    public function festivals()
    {
        return $this->belongsToMany(Festival::class, 'Appartenir', 'Id_Manifestation', 'Id_Festival');
    }

    public function festival()
    {
        return $this->belongsToMany(Festival::class, 'Appartenir', 'Id_Manifestation', 'Id_Festival');
    }

    // Relations with Sessions
    public function session()
    {
        return $this->belongsTo(Session::class, 'Id_Session', 'Id_Session');
    }

    // Relations with Reservations
    public function reservations()
    {
        return $this->hasMany(Reservation::class, 'Id_Manifestation', 'Id_Manifestation');
    }

    // Relations with Comments/Avis
    public function avis()
    {
        return $this->hasMany(Avis::class, 'Id_Manifestation', 'Id_Manifestation');
    }

    public function comments()
    {
        return $this->hasMany(Avis::class, 'Id_Manifestation', 'Id_Manifestation');
    }

    // Type-specific relationships
    public function concert()
    {
        return $this->hasOne(Concert::class, 'Id_Manifestation', 'Id_Manifestation');
    }

    public function conference()
    {
        return $this->hasOne(Conference::class, 'Id_Manifestation', 'Id_Manifestation');
    }

    public function atelier()
    {
        return $this->hasOne(Atelier::class, 'Id_Manifestation', 'Id_Manifestation');
    }

    public function exposition()
    {
        return $this->hasOne(Exposition::class, 'Id_Manifestation', 'Id_Manifestation');
    }
}
