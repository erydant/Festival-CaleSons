<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Statut extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Statut';
    protected $primaryKey = 'Id_Statut';
    public $timestamps = false;

    protected $fillable = [
        'nom',
        'description',
    ];

    public function reservations()
    {
        return $this->hasMany(Reservation::class, 'Id_Statut', 'Id_Statut');
    }
}
