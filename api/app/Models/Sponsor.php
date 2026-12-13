<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Sponsor extends Model
{
    protected $connection = 'calesons';
    protected $table = 'Sponsor';
    protected $primaryKey = 'Id_Sponsor';
    public $timestamps = false;

    protected $fillable = [
        'nom_entreprise',
        'secteur_activite',
        'contact_nom',
        'contact_email',
        'contact_telephone',
        'description',
        'url_logo',
        'url_site_web',
        'date_creation',
    ];

    public function partenariats()
    {
        return $this->hasMany(Partenariat::class, 'Id_Sponsor', 'Id_Sponsor');
    }
}
