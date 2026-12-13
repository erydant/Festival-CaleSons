<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

/**
 * Class Creer
 * 
 * @property int $Id_Festival
 * @property int $Id_Staff
 * 
 * @property Festival $festival
 * @property Staff $staff
 *
 * @package App\Models
 */
class Creer extends Model
{
	protected $table = 'Creer';
	public $incrementing = false;
	public $timestamps = false;

	protected $casts = [
		'Id_Festival' => 'int',
		'Id_Staff' => 'int'
	];

	public function festival()
	{
		return $this->belongsTo(Festival::class, 'Id_Festival');
	}

	public function staff()
	{
		return $this->belongsTo(Staff::class, 'Id_Staff');
	}
}
