<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Animateur extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Animateur';
    protected $primaryKey = 'Id_Personne';
    public $timestamps = false;

    protected $fillable = [
        'Id_Personne',
        'domaine_animation',
        'experience_annees',
    ];

    public function personne()
    {
        return $this->belongsTo(Personne::class, 'Id_Personne', 'Id_Personne');
    }

    public function ateliers()
    {
        return $this->belongsToMany(Atelier::class, 'Animer', 'Id_Personne', 'Id_Manifestation');
    }
}
