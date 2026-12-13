<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Carbon\Carbon;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Avi
 * 
 * @property int $Id_Avis
 * @property float|null $note
 * @property string|null $comm
 * @property Carbon|null $date_creation
 * @property int|null $statut_moderation
 * @property Carbon|null $date_moderation
 * @property string|null $motif_refus
 * @property int|null $Id_Manifestation
 * @property int|null $Id_Festival
 * @property int $Id_Utilisateur
 * 
 * @property Manifestation|null $manifestation
 * @property Festival|null $festival
 * @property Utilisateur $utilisateur
 * @property Statut|null $statut
 *
 * @package App\Models
 */
class Avi extends Model
{
	protected $table = 'Avis';
	protected $primaryKey = 'Id_Avis';
	public $timestamps = false;

	protected $casts = [
		'note' => 'float',
		'date_creation' => 'datetime',
		'statut_moderation' => 'int',
		'date_moderation' => 'datetime',
		'Id_Manifestation' => 'int',
		'Id_Festival' => 'int',
		'Id_Utilisateur' => 'int'
	];

	protected $fillable = [
		'note',
		'comm',
		'date_creation',
		'statut_moderation',
		'date_moderation',
		'motif_refus',
		'Id_Manifestation',
		'Id_Festival',
		'Id_Utilisateur'
	];

	public function manifestation()
	{
		return $this->belongsTo(Manifestation::class, 'Id_Manifestation');
	}

	public function festival()
	{
		return $this->belongsTo(Festival::class, 'Id_Festival');
	}

	public function utilisateur()
	{
		return $this->belongsTo(User::class, 'Id_Utilisateur');
	}

	public function statut()
	{
		return $this->belongsTo(Statut::class, 'statut_moderation');
	}
}
