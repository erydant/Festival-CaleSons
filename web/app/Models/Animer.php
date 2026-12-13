<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

/**
 * Class Animer
 * 
 * @property int $Id_Manifestation
 * @property int $Id_Personne
 * 
 * @property Atelier $atelier
 * @property Animateur $animateur
 *
 * @package App\Models
 */
class Animer extends Model
{
	protected $table = 'Animer';
	public $incrementing = false;
	public $timestamps = false;

	protected $casts = [
		'Id_Manifestation' => 'int',
		'Id_Personne' => 'int'
	];

	public function atelier()
	{
		return $this->belongsTo(Atelier::class, 'Id_Manifestation');
	}

	public function animateur()
	{
		return $this->belongsTo(Animateur::class, 'Id_Personne');
	}
}
