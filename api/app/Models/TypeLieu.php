<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class TypeLieu extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Type_Lieu';
    protected $primaryKey = 'Id_Type_Lieu';
    public $timestamps = false;

    protected $fillable = ['libelle'];

    public function lieux()
    {
        return $this->hasMany(Lieu::class, 'Id_Type_Lieu', 'Id_Type_Lieu');
    }
}
