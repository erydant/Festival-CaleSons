<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Carbon\Carbon;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Session
 * 
 * @property int $Id_Session
 * @property Carbon|null $date_
 * @property Carbon|null $heure_debut
 * @property Carbon|null $heure_fin
 * @property int $Id_Lieu
 * 
 * @property Lieu $lieu
 * @property Collection|Manifestation[] $manifestations
 *
 * @package App\Models
 */
class Session extends Model
{
	protected $table = 'Session';
	protected $primaryKey = 'Id_Session';
	public $timestamps = false;

	protected $casts = [
		'date_' => 'datetime',
		'heure_debut' => 'datetime',
		'heure_fin' => 'datetime',
		'Id_Lieu' => 'int'
	];

	protected $fillable = [
		'date_',
		'heure_debut',
		'heure_fin',
		'Id_Lieu'
	];

	public function lieu()
	{
		return $this->belongsTo(Lieu::class, 'Id_Lieu');
	}

	public function manifestations()
	{
		return $this->hasMany(Manifestation::class, 'Id_Session');
	}
}
