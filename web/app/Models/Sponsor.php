<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Sponsor
 * 
 * @property int $Id_Sponsor
 * @property string|null $nom_entreprise
 * @property string|null $secteur_act
 * @property string|null $contact_nom
 * @property string|null $contact_email
 * @property string|null $contact_tel
 * @property string|null $desc_
 * @property string|null $url_logo
 * @property string|null $url_site
 * 
 * @property Collection|Partenariat[] $partenariats
 * @property Collection|Sponsoriser[] $sponsorisers
 *
 * @package App\Models
 */
class Sponsor extends Model
{
	protected $table = 'Sponsor';
	protected $primaryKey = 'Id_Sponsor';
	public $timestamps = false;

	protected $fillable = [
		'nom_entreprise',
		'secteur_act',
		'contact_nom',
		'contact_email',
		'contact_tel',
		'desc_',
		'url_logo',
		'url_site'
	];

	public function partenariats()
	{
		return $this->hasMany(Partenariat::class, 'Id_Sponsor');
	}

	public function sponsorisers()
	{
		return $this->hasMany(Sponsoriser::class, 'Id_Sponsor');
	}
}
