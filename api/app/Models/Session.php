<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Session extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Session';
    protected $primaryKey = 'Id_Session';
    public $timestamps = false;

    protected $fillable = [
        'Id_Manifestation',
        'Id_Lieu',
        'date_session',
        'heure_debut',
        'heure_fin',
    ];

    public function manifestation()
    {
        return $this->belongsTo(Manifestation::class, 'Id_Manifestation', 'Id_Manifestation');
    }

    public function lieu()
    {
        return $this->belongsTo(Lieu::class, 'Id_Lieu', 'Id_Lieu');
    }

    public function validations_entree()
    {
        return $this->hasMany(ValidationEntree::class, 'Id_Session', 'Id_Session');
    }
}
