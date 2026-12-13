<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

/**
 * Class Exposer
 * 
 * @property int $Id_Manifestation
 * @property int $Id_Personne
 * 
 * @property Exposition $exposition
 * @property Artiste $artiste
 *
 * @package App\Models
 */
class Exposer extends Model
{
	protected $table = 'Exposer';
	public $incrementing = false;
	public $timestamps = false;

	protected $casts = [
		'Id_Manifestation' => 'int',
		'Id_Personne' => 'int'
	];

	public function exposition()
	{
		return $this->belongsTo(Exposition::class, 'Id_Manifestation');
	}

	public function artiste()
	{
		return $this->belongsTo(Artiste::class, 'Id_Personne');
	}
}
