<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

/**
 * Class Interpreter
 * 
 * @property int $Id_Manifestation
 * @property int $Id_Personne
 * 
 * @property Concert $concert
 * @property Artiste $artiste
 *
 * @package App\Models
 */
class Interpreter extends Model
{
	protected $table = 'Interpreter';
	public $incrementing = false;
	public $timestamps = false;

	protected $casts = [
		'Id_Manifestation' => 'int',
		'Id_Personne' => 'int'
	];

	public function concert()
	{
		return $this->belongsTo(Concert::class, 'Id_Manifestation');
	}

	public function artiste()
	{
		return $this->belongsTo(Artiste::class, 'Id_Personne');
	}
}
