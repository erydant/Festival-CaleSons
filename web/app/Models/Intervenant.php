<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Intervenant
 * 
 * @property int $Id_Personne
 * @property string|null $specialite
 * @property string|null $organisme
 * 
 * @property Personne $personne
 * @property Collection|Intervenir[] $intervenirs
 *
 * @package App\Models
 */
class Intervenant extends Model
{
	protected $table = 'Intervenant';
	protected $primaryKey = 'Id_Personne';
	public $incrementing = false;
	public $timestamps = false;

	protected $casts = [
		'Id_Personne' => 'int'
	];

	protected $fillable = [
		'specialite',
		'organisme'
	];

	public function personne()
	{
		return $this->belongsTo(Personne::class, 'Id_Personne');
	}

	public function intervenirs()
	{
		return $this->hasMany(Intervenir::class, 'Id_Personne');
	}
}
