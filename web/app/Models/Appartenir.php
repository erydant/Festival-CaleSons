<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

/**
 * Class Appartenir
 * 
 * @property int $Id_Festival
 * @property int $Id_Manifestation
 * 
 * @property Festival $festival
 * @property Manifestation $manifestation
 *
 * @package App\Models
 */
class Appartenir extends Model
{
	protected $table = 'Appartenir';
	public $incrementing = false;
	public $timestamps = false;

	protected $casts = [
		'Id_Festival' => 'int',
		'Id_Manifestation' => 'int'
	];

	public function festival()
	{
		return $this->belongsTo(Festival::class, 'Id_Festival');
	}

	public function manifestation()
	{
		return $this->belongsTo(Manifestation::class, 'Id_Manifestation');
	}
}
