<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Lieu extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Lieu';
    protected $primaryKey = 'Id_Lieu';
    public $timestamps = false;

    protected $fillable = [
        'nom_lieu',
        'adresse',
        'capacite_max',
        'Id_Type_Lieu',
        'description_equipements',
    ];

    public function type()
    {
        return $this->belongsTo(TypeLieu::class, 'Id_Type_Lieu', 'Id_Type_Lieu');
    }

    public function sessions()
    {
        return $this->hasMany(Session::class, 'Id_Lieu', 'Id_Lieu');
    }
}
