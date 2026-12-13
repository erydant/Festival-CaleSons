<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Foundation\Auth\User as Authenticatable;
use Laravel\Sanctum\HasApiTokens;

class Staff extends Authenticatable
{
    use HasApiTokens;
    protected $connection = 'calesons';
    protected $table = 'Staff';
    protected $primaryKey = 'Id_Staff';
    public $timestamps = false;

    protected $fillable = [
        'nom',
        'prenom',
        'email',
        'telephone',
        'mdp',
        'role',
    ];

    protected $hidden = ['mdp'];

    public function festivals()
    {
        return $this->belongsToMany(Festival::class, 'Creer', 'Id_Staff', 'Id_Festival');
    }

    public function validations_entree()
    {
        return $this->hasMany(ValidationEntree::class, 'Id_Staff', 'Id_Staff');
    }

    public function avis_moderes()
    {
        return $this->hasMany(Avis::class, 'Id_Moderateur', 'Id_Staff');
    }
}
