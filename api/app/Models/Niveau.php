<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Niveau extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Niveau';
    protected $primaryKey = 'Id_Niveau';
    public $timestamps = false;

    protected $fillable = [
        'libelle_niveau',
        'quota_places_max',
    ];

    public function partenariats()
    {
        return $this->hasMany(Partenariat::class, 'Id_Niveau', 'Id_Niveau');
    }
}
