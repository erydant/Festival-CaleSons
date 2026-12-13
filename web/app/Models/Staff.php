<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Staff
 * 
 * @property int $Id_Staff
 * @property string|null $nom
 * @property string|null $prenom
 * @property string|null $email
 * @property string|null $telephone
 * @property string|null $mdp
 * @property string|null $role
 * 
 * @property Collection|Creer[] $creers
 * @property Collection|ValidationEntree[] $validation_entrees
 *
 * @package App\Models
 */
class Staff extends Model
{
	protected $table = 'Staff';
	protected $primaryKey = 'Id_Staff';
	public $timestamps = false;

	protected $fillable = [
		'nom',
		'prenom',
		'email',
		'telephone',
		'mdp',
		'role'
	];

	public function creers()
	{
		return $this->hasMany(Creer::class, 'Id_Staff');
	}

	public function validation_entrees()
	{
		return $this->hasMany(ValidationEntree::class, 'Id_Staff');
	}
}
