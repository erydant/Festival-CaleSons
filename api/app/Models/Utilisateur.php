<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Utilisateur extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Utilisateur';
    protected $primaryKey = 'Id_Utilisateur';
    public $timestamps = false;

    protected $fillable = [
        'nom',
        'prenom',
        'email',
        'telephone',
        'mdp',
        'remember_token',
    ];

    protected $hidden = ['mdp'];

    public function reservations()
    {
        return $this->hasMany(Reservation::class, 'Id_Utilisateur', 'Id_Utilisateur');
    }

    public function commentaires()
    {
        return $this->hasMany(Avis::class, 'Id_Utilisateur', 'Id_Utilisateur');
    }

    public function commandes()
    {
        return $this->hasMany(Commande::class, 'Id_Utilisateur', 'Id_Utilisateur');
    }
}
