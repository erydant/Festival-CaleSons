<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Lieu
 * 
 * @property int $Id_Lieu
 * @property string|null $nom_lieu
 * @property string|null $adresse
 * @property int|null $capacite_max
 * @property int|null $type_lieu
 * @property string|null $equipements
 * 
 * @property Collection|Session[] $sessions
 *
 * @package App\Models
 */
class Lieu extends Model
{
	protected $table = 'Lieu';
	protected $primaryKey = 'Id_Lieu';
	public $timestamps = false;

	protected $casts = [
		'capacite_max' => 'int',
		'type_lieu' => 'int'
	];

	protected $fillable = [
		'nom_lieu',
		'adresse',
		'capacite_max',
		'type_lieu',
		'equipements'
	];

	public function type_lieu()
	{
		return $this->belongsTo(TypeLieu::class, 'type_lieu');
	}

	public function sessions()
	{
		return $this->hasMany(Session::class, 'Id_Lieu');
	}
}
