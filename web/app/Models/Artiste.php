<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Artiste
 * 
 * @property int $Id_Personne
 * @property string|null $domaine
 * @property string|null $url_facebook
 * @property string|null $url_site_web
 * 
 * @property Personne $personne
 * @property Collection|Exposer[] $exposers
 * @property Collection|Interpreter[] $interpreters
 *
 * @package App\Models
 */
class Artiste extends Model
{
	protected $table = 'Artiste';
	protected $primaryKey = 'Id_Personne';
	public $incrementing = false;
	public $timestamps = false;

	protected $casts = [
		'Id_Personne' => 'int'
	];

	protected $fillable = [
		'domaine',
		'url_facebook',
		'url_site_web'
	];

	public function personne()
	{
		return $this->belongsTo(Personne::class, 'Id_Personne');
	}

	public function exposers()
	{
		return $this->hasMany(Exposer::class, 'Id_Personne');
	}

	public function interpreters()
	{
		return $this->hasMany(Interpreter::class, 'Id_Personne');
	}
}
