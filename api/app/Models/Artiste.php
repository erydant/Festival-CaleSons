<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Artiste extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Artiste';
    protected $primaryKey = 'Id_Personne';
    public $timestamps = false;

    protected $fillable = [
        'Id_Personne',
        'domaine_artistique',
        'url_facebook',
        'url_site_web',
    ];

    public function personne()
    {
        return $this->belongsTo(Personne::class, 'Id_Personne', 'Id_Personne');
    }

    public function concerts()
    {
        return $this->belongsToMany(Concert::class, 'Interpreter', 'Id_Personne', 'Id_Manifestation');
    }

    public function expositions()
    {
        return $this->belongsToMany(Exposition::class, 'Exposer', 'Id_Personne', 'Id_Manifestation');
    }
}
