<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Concert extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Concert';
    protected $primaryKey = 'Id_Manifestation';
    public $timestamps = false;

    protected $fillable = [
        'Id_Manifestation',
        'duree',
    ];

    public function manifestation()
    {
        return $this->belongsTo(Manifestation::class, 'Id_Manifestation', 'Id_Manifestation');
    }

    public function artistes()
    {
        return $this->belongsToMany(Artiste::class, 'Interpreter', 'Id_Manifestation', 'Id_Personne');
    }
}
