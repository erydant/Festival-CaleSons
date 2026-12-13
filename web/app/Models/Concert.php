<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Carbon\Carbon;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Concert
 * 
 * @property int $Id_Manifestation
 * @property Carbon|null $duree
 * 
 * @property Manifestation $manifestation
 * @property Collection|Interpreter[] $interpreters
 *
 * @package App\Models
 */
class Concert extends Model
{
	protected $table = 'Concert';
	protected $primaryKey = 'Id_Manifestation';
	public $incrementing = false;
	public $timestamps = false;

	protected $casts = [
		'Id_Manifestation' => 'int',
		'duree' => 'datetime'
	];

	protected $fillable = [
		'duree'
	];

	public function manifestation()
	{
		return $this->belongsTo(Manifestation::class, 'Id_Manifestation');
	}

	public function interpreters()
	{
		return $this->hasMany(Interpreter::class, 'Id_Manifestation');
	}
}
