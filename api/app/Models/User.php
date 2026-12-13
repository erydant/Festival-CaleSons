<?php

namespace App\Models;

// use Illuminate\Contracts\Auth\MustVerifyEmail;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Foundation\Auth\User as Authenticatable;
use Illuminate\Notifications\Notifiable;
use Laravel\Sanctum\HasApiTokens;

class User extends Authenticatable
{
    /** @use HasFactory<\Database\Factories\UserFactory> */
    use HasFactory, Notifiable, HasApiTokens;

    protected $connection = 'calesons';
    protected $table = 'Utilisateur';
    protected $primaryKey = 'Id_Utilisateur';
    public $timestamps = false;

    /**
     * The attributes that are mass assignable.
     *
     * @var list<string>
     */
    protected $fillable = [
        'nom',
        'prenom',
        'email',
        'telephone',
        'mdp',
        'remember_token',
    ];

    /**
     * The attributes that should be hidden for serialization.
     *
     * @var list<string>
     */
    protected $hidden = [
        'mdp',
        'remember_token',
    ];

    /**
     * Get the attributes that should be cast.
     *
     * @return array<string, string>
     */
    protected function casts(): array
    {
        return [
            'date_inscription' => 'datetime',
        ];
    }

    public function reservations()
    {
        return $this->hasMany(Reservation::class, 'Id_Utilisateur', 'Id_Utilisateur');
    }

    public function avis()
    {
        return $this->hasMany(Avis::class, 'Id_Utilisateur', 'Id_Utilisateur');
    }

    public function comments()
    {
        return $this->hasMany(Avis::class, 'Id_Utilisateur', 'Id_Utilisateur');
    }

    public function commandes()
    {
        return $this->hasMany(Commande::class, 'Id_Utilisateur', 'Id_Utilisateur');
    }

    // Override getAuthPassword for compatibility with mdp column
    public function getAuthPassword()
    {
        return $this->mdp;
    }
}
