<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

/**
 * Class Effectuer
 * 
 * @property int $Id_Utilisateur
 * @property int $Id_Commande
 * 
 * @property Utilisateur $utilisateur
 * @property Commande $commande
 *
 * @package App\Models
 */
class Effectuer extends Model
{
	protected $table = 'Effectuer';
	public $incrementing = false;
	public $timestamps = false;

	protected $casts = [
		'Id_Utilisateur' => 'int',
		'Id_Commande' => 'int'
	];

	public function utilisateur()
	{
		return $this->belongsTo(Utilisateur::class, 'Id_Utilisateur');
	}

	public function commande()
	{
		return $this->belongsTo(Commande::class, 'Id_Commande');
	}
}
