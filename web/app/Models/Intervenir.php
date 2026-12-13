<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

/**
 * Class Intervenir
 * 
 * @property int $Id_Manifestation
 * @property int $Id_Personne
 * 
 * @property Conference $conference
 * @property Intervenant $intervenant
 *
 * @package App\Models
 */
class Intervenir extends Model
{
	protected $table = 'Intervenir';
	public $incrementing = false;
	public $timestamps = false;

	protected $casts = [
		'Id_Manifestation' => 'int',
		'Id_Personne' => 'int'
	];

	public function conference()
	{
		return $this->belongsTo(Conference::class, 'Id_Manifestation');
	}

	public function intervenant()
	{
		return $this->belongsTo(Intervenant::class, 'Id_Personne');
	}
}
