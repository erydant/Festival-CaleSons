<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

/**
 * Class Personne
 * 
 * @property int $Id_Personne
 * @property string|null $nom
 * @property string|null $prenom
 * @property string|null $email
 * @property string|null $telephone
 * 
 * @property Animateur|null $animateur
 * @property Artiste|null $artiste
 * @property Intervenant|null $intervenant
 *
 * @package App\Models
 */
class Personne extends Model
{
	protected $table = 'Personne';
	protected $primaryKey = 'Id_Personne';
	public $timestamps = false;

	protected $fillable = [
		'nom',
		'prenom',
		'email',
		'telephone'
	];

	public function animateur()
	{
		return $this->hasOne(Animateur::class, 'Id_Personne');
	}

	public function artiste()
	{
		return $this->hasOne(Artiste::class, 'Id_Personne');
	}

	public function intervenant()
	{
		return $this->hasOne(Intervenant::class, 'Id_Personne');
	}
}
