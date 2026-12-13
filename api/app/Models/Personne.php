<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Personne extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Personne';
    protected $primaryKey = 'Id_Personne';
    public $timestamps = false;

    protected $fillable = [
        'nom',
        'prenom',
        'biographie',
        'email',
        'telephone',
    ];
}
