<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Conference
 * 
 * @property int $Id_Manifestation
 * @property string|null $problematique_debat
 * 
 * @property Manifestation $manifestation
 * @property Collection|Intervenir[] $intervenirs
 *
 * @package App\Models
 */
class Conference extends Model
{
	protected $table = 'Conference';
	protected $primaryKey = 'Id_Manifestation';
	public $incrementing = false;
	public $timestamps = false;

	protected $casts = [
		'Id_Manifestation' => 'int'
	];

	protected $fillable = [
		'problematique_debat'
	];

	public function manifestation()
	{
		return $this->belongsTo(Manifestation::class, 'Id_Manifestation');
	}

	public function intervenirs()
	{
		return $this->hasMany(Intervenir::class, 'Id_Manifestation');
	}
}
