<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Animateur
 * 
 * @property int $Id_Personne
 * @property string|null $domaine
 * @property int|null $experience
 * 
 * @property Personne $personne
 * @property Collection|Animer[] $animers
 *
 * @package App\Models
 */
class Animateur extends Model
{
	protected $table = 'Animateur';
	protected $primaryKey = 'Id_Personne';
	public $incrementing = false;
	public $timestamps = false;

	protected $casts = [
		'Id_Personne' => 'int',
		'experience' => 'int'
	];

	protected $fillable = [
		'domaine',
		'experience'
	];

	public function personne()
	{
		return $this->belongsTo(Personne::class, 'Id_Personne');
	}

	public function animers()
	{
		return $this->hasMany(Animer::class, 'Id_Personne');
	}
}
