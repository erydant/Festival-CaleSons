<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Atelier
 * 
 * @property int $Id_Manifestation
 * 
 * @property Manifestation $manifestation
 * @property Collection|Animer[] $animers
 *
 * @package App\Models
 */
class Atelier extends Model
{
	protected $table = 'Atelier';
	protected $primaryKey = 'Id_Manifestation';
	public $incrementing = false;
	public $timestamps = false;

	protected $casts = [
		'Id_Manifestation' => 'int'
	];

	public function manifestation()
	{
		return $this->belongsTo(Manifestation::class, 'Id_Manifestation');
	}

	public function animers()
	{
		return $this->hasMany(Animer::class, 'Id_Manifestation');
	}
}
