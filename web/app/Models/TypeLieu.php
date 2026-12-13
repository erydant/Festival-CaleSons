<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;

/**
 * Class TypeLieu
 * 
 * @property int $id
 * @property string $libelle
 * 
 * @property Collection|Lieu[] $lieus
 *
 * @package App\Models
 */
class TypeLieu extends Model
{
	protected $table = 'Type_Lieu';
	public $timestamps = false;

	protected $fillable = [
		'libelle'
	];

	public function lieus()
	{
		return $this->hasMany(Lieu::class, 'type_lieu');
	}
}
