<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class ValidationEntree extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Validation_Entree';
    protected $primaryKey = 'Id_Validation';
    public $timestamps = false;

    protected $fillable = [
        'Id_Reservation',
        'Id_Staff',
        'Id_Session',
        'date_heure_scan',
        'nb_personnes_entrees',
    ];

    public function reservation()
    {
        return $this->belongsTo(Reservation::class, 'Id_Reservation', 'Id_Reservation');
    }

    public function staff()
    {
        return $this->belongsTo(Staff::class, 'Id_Staff', 'Id_Staff');
    }

    public function session()
    {
        return $this->belongsTo(Session::class, 'Id_Session', 'Id_Session');
    }
}
