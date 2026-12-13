<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Atelier extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Atelier';
    protected $primaryKey = 'Id_Manifestation';
    public $timestamps = false;

    protected $fillable = [
        'Id_Manifestation',
        'materiel_requis',
        'niveau_requis',
    ];

    public function manifestation()
    {
        return $this->belongsTo(Manifestation::class, 'Id_Manifestation', 'Id_Manifestation');
    }

    public function animateurs()
    {
        return $this->belongsToMany(Animateur::class, 'Animer', 'Id_Manifestation', 'Id_Personne');
    }
}
