<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Carbon\Carbon;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Reservation
 * 
 * @property int $Id_Reservation
 * @property Carbon|null $date_reservation
 * @property string|null $mode_obtention
 * @property string|null $qr_code
 * @property float|null $prix_payer
 * @property Carbon|null $date_utilisation
 * @property int $Id_Statut
 * @property int|null $Id_Manifestation
 * @property int $Id_Utilisateur
 * @property int|null $id_festival
 * @property string $stripe_payment_id
 * 
 * @property Statut $statut
 * @property Manifestation|null $manifestation
 * @property Utilisateur $utilisateur
 * @property Festival|null $festival
 * @property Collection|Commande[] $commandes
 * @property Collection|Partenariat[] $partenariats
 * @property ValidationEntree|null $validation_entree
 *
 * @package App\Models
 */
class Reservation extends Model
{
	protected $table = 'Reservation';
	protected $primaryKey = 'Id_Reservation';
	public $timestamps = false;

	protected $casts = [
		'date_reservation' => 'datetime',
		'prix_payer' => 'float',
		'date_utilisation' => 'datetime',
		'Id_Statut' => 'int',
		'Id_Manifestation' => 'int',
		'Id_Utilisateur' => 'int',
		'id_festival' => 'int'
	];

	protected $fillable = [
		'date_reservation',
		'mode_obtention',
		'qr_code',
		'prix_payer',
		'date_utilisation',
		'Id_Statut',
		'Id_Manifestation',
		'Id_Utilisateur',
		'id_festival',
		'stripe_payment_id'
	];

	public function statut()
	{
		return $this->belongsTo(Statut::class, 'Id_Statut');
	}

	public function manifestation()
	{
		return $this->belongsTo(Manifestation::class, 'Id_Manifestation');
	}

	public function utilisateur()
	{
		return $this->belongsTo(User::class, 'Id_Utilisateur');
	}

	public function festival()
	{
		return $this->belongsTo(Festival::class, 'id_festival');
	}

	public function commandes()
	{
		return $this->belongsToMany(Commande::class, 'Commande_Reservation', 'Id_Reservation', 'Id_Commande');
	}

	public function partenariats()
	{
		return $this->hasMany(Partenariat::class, 'Id_Reservation');
	}

	public function validation_entree()
	{
		return $this->hasOne(ValidationEntree::class, 'Id_Reservation');
	}
}
