<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Actualite extends Model
{
    protected $connection = 'calesons';
    protected $table = 'actualiter';
    protected $primaryKey = 'id_actu';
    public $timestamps = false;

    protected $fillable = [
        'titre',
        'message',
        'id_staff',
        'created_at',
    ];

    public function staff()
    {
        return $this->belongsTo(Staff::class, 'id_staff', 'Id_Staff');
    }
}
