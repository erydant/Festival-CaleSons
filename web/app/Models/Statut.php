<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Statut
 * 
 * @property int $Id_Statut
 * @property string|null $etat
 * 
 * @property Collection|Avi[] $avis
 * @property Collection|Reservation[] $reservations
 *
 * @package App\Models
 */
class Statut extends Model
{
	protected $table = 'Statut';
	protected $primaryKey = 'Id_Statut';
	public $timestamps = false;

	protected $fillable = [
		'etat'
	];

	public function avis()
	{
		return $this->hasMany(Avi::class, 'statut_moderation');
	}

	public function reservations()
	{
		return $this->hasMany(Reservation::class, 'Id_Statut');
	}
}
