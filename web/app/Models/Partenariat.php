<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Carbon\Carbon;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Partenariat
 * 
 * @property int $Id_Partenariat
 * @property float|null $montant_contribution
 * @property Carbon|null $date_signature
 * @property int|null $Id_Festival
 * @property int $Id_Niveau
 * @property int $Id_Sponsor
 * @property int|null $Id_Reservation
 * 
 * @property Festival|null $festival
 * @property Niveau $niveau
 * @property Sponsor $sponsor
 * @property Reservation|null $reservation
 *
 * @package App\Models
 */
class Partenariat extends Model
{
	protected $table = 'Partenariat';
	protected $primaryKey = 'Id_Partenariat';
	public $timestamps = false;

	protected $casts = [
		'montant_contribution' => 'float',
		'date_signature' => 'datetime',
		'Id_Festival' => 'int',
		'Id_Niveau' => 'int',
		'Id_Sponsor' => 'int',
		'Id_Reservation' => 'int'
	];

	protected $fillable = [
		'montant_contribution',
		'date_signature',
		'Id_Festival',
		'Id_Niveau',
		'Id_Sponsor',
		'Id_Reservation'
	];

	public function festival()
	{
		return $this->belongsTo(Festival::class, 'Id_Festival');
	}

	public function niveau()
	{
		return $this->belongsTo(Niveau::class, 'Id_Niveau');
	}

	public function sponsor()
	{
		return $this->belongsTo(Sponsor::class, 'Id_Sponsor');
	}

	public function reservation()
	{
		return $this->belongsTo(Reservation::class, 'Id_Reservation');
	}
}
