<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Carbon\Carbon;
use Illuminate\Database\Eloquent\Model;

/**
 * Class ValidationEntree
 * 
 * @property int $Id_Reservation
 * @property Carbon|null $heure_validation
 * @property int $Id_Staff
 * 
 * @property Reservation $reservation
 * @property Staff $staff
 *
 * @package App\Models
 */
class ValidationEntree extends Model
{
	protected $table = 'validation_entree';
	protected $primaryKey = 'Id_Reservation';
	public $incrementing = false;
	public $timestamps = false;

	protected $casts = [
		'Id_Reservation' => 'int',
		'heure_validation' => 'datetime',
		'Id_Staff' => 'int'
	];

	protected $fillable = [
		'heure_validation',
		'Id_Staff'
	];

	public function reservation()
	{
		return $this->belongsTo(Reservation::class, 'Id_Reservation');
	}

	public function staff()
	{
		return $this->belongsTo(Staff::class, 'Id_Staff');
	}
}
