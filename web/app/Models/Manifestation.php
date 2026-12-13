<?php

/**
 * Created by Reliese Model.
 */

namespace App\Models;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;

/**
 * Class Manifestation
 * 
 * @property int $Id_Manifestation
 * @property string|null $titre
 * @property string|null $resume
 * @property string|null $url_affiche
 * @property string|null $public_vise
 * @property int|null $jauge_max
 * @property bool|null $est_payante
 * @property float|null $prix
 * @property int $Id_Session
 * 
 * @property Session $session
 * @property Collection|Appartenir[] $appartenirs
 * @property Atelier|null $atelier
 * @property Collection|Avi[] $avis
 * @property Concert|null $concert
 * @property Conference|null $conference
 * @property Exposition|null $exposition
 * @property Collection|Reservation[] $reservations
 *
 * @package App\Models
 */
class Manifestation extends Model
{
	protected $table = 'Manifestation';
	protected $primaryKey = 'Id_Manifestation';
	public $timestamps = false;

	protected $casts = [
		'jauge_max' => 'int',
		'est_payante' => 'bool',
		'prix' => 'float',
		'Id_Session' => 'int'
	];

	protected $fillable = [
		'titre',
		'resume',
		'url_affiche',
		'public_vise',
		'jauge_max',
		'est_payante',
		'prix',
		'Id_Session'
	];

	public function session()
	{
		return $this->belongsTo(Session::class, 'Id_Session');
	}

	public function appartenirs()
	{
		return $this->hasMany(Appartenir::class, 'Id_Manifestation');
	}

	public function atelier()
	{
		return $this->hasOne(Atelier::class, 'Id_Manifestation');
	}

	public function avis()
	{
		return $this->hasMany(Avi::class, 'Id_Manifestation');
	}

	public function concert()
	{
		return $this->hasOne(Concert::class, 'Id_Manifestation');
	}

	public function conference()
	{
		return $this->hasOne(Conference::class, 'Id_Manifestation');
	}

	public function exposition()
	{
		return $this->hasOne(Exposition::class, 'Id_Manifestation');
	}

	public function reservations()
	{
		return $this->hasMany(Reservation::class, 'Id_Manifestation');
	}

	// Artistes via Concert (Interpreter)
	public function artistesConcert()
	{
		return $this->hasManyThrough(
			Artiste::class,
			Interpreter::class,
			'Id_Manifestation',
			'Id_Personne',
			'Id_Manifestation',
			'Id_Personne'
		);
	}

	// Artistes via Exposition (Exposer)
	public function artistesExposition()
	{
		return $this->hasManyThrough(
			Artiste::class,
			Exposer::class,
			'Id_Manifestation',
			'Id_Personne',
			'Id_Manifestation',
			'Id_Personne'
		);
	}

	// Intervenants via Conference (Intervenir)
	public function intervenants()
	{
		return $this->hasManyThrough(
			Intervenant::class,
			Intervenir::class,
			'Id_Manifestation',
			'Id_Personne',
			'Id_Manifestation',
			'Id_Personne'
		);
	}

	// Animateurs via Atelier (Animer)
	public function animateurs()
	{
		return $this->hasManyThrough(
			Animateur::class,
			Animer::class,
			'Id_Manifestation',
			'Id_Personne',
			'Id_Manifestation',
			'Id_Personne'
		);
	}

	// Méthode pour récupérer tous les artistes (concert + exposition)
	public function tousLesArtistes()
	{
		$artistesConcert = $this->artistesConcert()->with('personne')->get();
		$artistesExposition = $this->artistesExposition()->with('personne')->get();
		return $artistesConcert->merge($artistesExposition)->unique('Id_Personne');
	}

	public function estTermine()
	{
		return $this->session && $this->session->date_ && $this->session->date_->isPast();
	}
}
