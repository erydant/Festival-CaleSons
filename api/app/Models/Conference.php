<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Conference extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Conference';
    protected $primaryKey = 'Id_Manifestation';
    public $timestamps = false;

    protected $fillable = [
        'Id_Manifestation',
        'problematique_debat',
    ];

    public function manifestation()
    {
        return $this->belongsTo(Manifestation::class, 'Id_Manifestation', 'Id_Manifestation');
    }

    public function intervenants()
    {
        return $this->belongsToMany(Intervenant::class, 'Intervenir', 'Id_Manifestation', 'Id_Personne')
                    ->withPivot('role');
    }
}
