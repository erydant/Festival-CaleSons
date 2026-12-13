<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Exposition extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Exposition';
    protected $primaryKey = 'Id_Manifestation';
    public $timestamps = false;

    protected $fillable = [
        'Id_Manifestation',
        'type_expo',
        'theme_expo',
    ];

    public function manifestation()
    {
        return $this->belongsTo(Manifestation::class, 'Id_Manifestation', 'Id_Manifestation');
    }

    public function artistes()
    {
        return $this->belongsToMany(Artiste::class, 'Exposer', 'Id_Manifestation', 'Id_Personne');
    }
}
