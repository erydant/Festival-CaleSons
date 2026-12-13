<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Carbon\Carbon;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Actualite
 * 
 * @property int $id_actu
 * @property string|null $message
 * @property string|null $titre
 * @property int|null $id_staff
 * @property Carbon|null $created_at
 * @property Carbon|null $updated_at
 * 
 * @property Staff|null $staff
 *
 * @package App\Models
 */
class Actualiter extends Model
{
	protected $table = 'actualiter';
	protected $primaryKey = 'id_actu';
	public $timestamps = true;

	protected $casts = [
		'id_staff' => 'int'
	];

	protected $fillable = [
		'message',
		'titre',
		'id_staff'
	];

	public function staff()
	{
		return $this->belongsTo(Staff::class, 'id_staff');
	}
}
