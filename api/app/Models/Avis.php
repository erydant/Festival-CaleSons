<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Avis extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Avis';
    protected $primaryKey = 'Id_Avis';
    public $timestamps = false;

    protected $fillable = [
        'Id_Utilisateur',
        'Id_Manifestation',
        'Id_Festival',
        'Id_Moderateur',
        'note',
        'comm',
        'date_creation',
        'statut_moderation',
        'date_moderation',
        'motif_refus',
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

    public function moderateur()
    {
        return $this->belongsTo(Staff::class, 'Id_Moderateur', 'Id_Staff');
    }
}
