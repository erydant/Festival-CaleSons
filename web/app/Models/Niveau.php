<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Niveau
 * 
 * @property int $Id_Niveau
 * @property string|null $libelle_niveau
 * @property int|null $quota_places_offertes
 * 
 * @property Collection|Partenariat[] $partenariats
 *
 * @package App\Models
 */
class Niveau extends Model
{
	protected $table = 'Niveau';
	protected $primaryKey = 'Id_Niveau';
	public $timestamps = false;

	protected $casts = [
		'quota_places_offertes' => 'int'
	];

	protected $fillable = [
		'libelle_niveau',
		'quota_places_offertes'
	];

	public function partenariats()
	{
		return $this->hasMany(Partenariat::class, 'Id_Niveau');
	}
}
