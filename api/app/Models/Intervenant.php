<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Intervenant extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Intervenant';
    protected $primaryKey = 'Id_Personne';
    public $timestamps = false;

    protected $fillable = [
        'Id_Personne',
        'specialite',
        'organisme',
    ];

    public function personne()
    {
        return $this->belongsTo(Personne::class, 'Id_Personne', 'Id_Personne');
    }

    public function conferences()
    {
        return $this->belongsToMany(Conference::class, 'Intervenir', 'Id_Personne', 'Id_Manifestation')
                    ->withPivot('role');
    }
}
