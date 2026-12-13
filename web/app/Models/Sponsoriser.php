<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Carbon\Carbon;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Sponsoriser
 * 
 * @property int $Id_Festival
 * @property int $Id_Sponsor
 * @property string $code_sponsor
 * @property Carbon|null $date_utilisation
 * 
 * @property Festival $festival
 * @property Sponsor $sponsor
 *
 * @package App\Models
 */
class Sponsoriser extends Model
{
	protected $table = 'Sponsoriser';
	public $incrementing = false;
	public $timestamps = false;

	protected $casts = [
		'Id_Festival' => 'int',
		'Id_Sponsor' => 'int',
		'date_utilisation' => 'datetime'
	];

	protected $fillable = [
		'date_utilisation'
	];

	public function festival()
	{
		return $this->belongsTo(Festival::class, 'Id_Festival');
	}

	public function sponsor()
	{
		return $this->belongsTo(Sponsor::class, 'Id_Sponsor');
	}
}
