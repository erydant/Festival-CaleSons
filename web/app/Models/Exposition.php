<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Exposition
 * 
 * @property int $Id_Manifestation
 * @property string|null $type_expo
 * @property string|null $theme_expo
 * 
 * @property Manifestation $manifestation
 * @property Collection|Exposer[] $exposers
 *
 * @package App\Models
 */
class Exposition extends Model
{
	protected $table = 'Exposition';
	protected $primaryKey = 'Id_Manifestation';
	public $incrementing = false;
	public $timestamps = false;

	protected $casts = [
		'Id_Manifestation' => 'int'
	];

	protected $fillable = [
		'type_expo',
		'theme_expo'
	];

	public function manifestation()
	{
		return $this->belongsTo(Manifestation::class, 'Id_Manifestation');
	}

	public function exposers()
	{
		return $this->hasMany(Exposer::class, 'Id_Manifestation');
	}
}
