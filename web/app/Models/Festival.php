<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Carbon\Carbon;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Festival
 * 
 * @property int $Id_Festival
 * @property Carbon|null $annee
 * @property string|null $theme
 * @property string|null $adresse
 * @property Carbon|null $date_debut
 * @property Carbon|null $date_fin
 * @property float|null $prix
 * @property string|null $url_logo
 * 
 * @property Collection|Appartenir[] $appartenirs
 * @property Collection|Avi[] $avis
 * @property Collection|Creer[] $creers
 * @property Collection|Partenariat[] $partenariats
 * @property Collection|Reservation[] $reservations
 * @property Collection|Sponsoriser[] $sponsorisers
 *
 * @package App\Models
 */
class Festival extends Model
{
	protected $table = 'Festival';
	protected $primaryKey = 'Id_Festival';
	public $timestamps = false;

	protected $casts = [
		'annee' => 'datetime',
		'date_debut' => 'datetime',
		'date_fin' => 'datetime',
		'prix' => 'float'
	];

	protected $fillable = [
		'annee',
		'theme',
		'adresse',
		'date_debut',
		'date_fin',
		'prix',
		'url_logo'
	];

	public function appartenirs()
	{
		return $this->hasMany(Appartenir::class, 'Id_Festival');
	}

	public function avis()
	{
		return $this->hasMany(Avi::class, 'Id_Festival');
	}

	public function creers()
	{
		return $this->hasMany(Creer::class, 'Id_Festival');
	}

	public function partenariats()
	{
		return $this->hasMany(Partenariat::class, 'Id_Festival');
	}

	public function reservations()
	{
		return $this->hasMany(Reservation::class, 'id_festival');
	}

	public function sponsorisers()
	{
		return $this->hasMany(Sponsoriser::class, 'Id_Festival');
	}

	public function estTermine()
	{
		return $this->date_fin && $this->date_fin->isPast();
	}
}
