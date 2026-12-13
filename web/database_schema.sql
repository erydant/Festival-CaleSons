-- Script SQL pour la base de données du Festival
-- Date de création : 5 février 2026
-- Base de données : ap4_laravel

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";

-- ============================================================
-- 1. CRÉATION DES TABLES PRINCIPALES
-- ============================================================

-- Table Utilisateur
CREATE TABLE IF NOT EXISTS `Utilisateur` (
  `Id_Utilisateur` INT(11) NOT NULL AUTO_INCREMENT,
  `nom` VARCHAR(100) DEFAULT NULL,
  `prenom` VARCHAR(100) DEFAULT NULL,
  `email` VARCHAR(255) NOT NULL UNIQUE,
  `telephone` VARCHAR(20) DEFAULT NULL,
  `mdp` VARCHAR(255) NOT NULL,
  `remember_token` VARCHAR(100) DEFAULT NULL,
  PRIMARY KEY (`Id_Utilisateur`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Staff
CREATE TABLE IF NOT EXISTS `Staff` (
  `Id_Staff` INT(11) NOT NULL AUTO_INCREMENT,
  `nom` VARCHAR(100) DEFAULT NULL,
  `prenom` VARCHAR(100) DEFAULT NULL,
  `email` VARCHAR(255) DEFAULT NULL,
  `telephone` VARCHAR(20) DEFAULT NULL,
  `mdp` VARCHAR(255) DEFAULT NULL,
  `role` VARCHAR(50) DEFAULT NULL,
  PRIMARY KEY (`Id_Staff`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Festival
CREATE TABLE IF NOT EXISTS `Festival` (
  `Id_Festival` INT(11) NOT NULL AUTO_INCREMENT,
  `annee` DATETIME DEFAULT NULL,
  `theme` VARCHAR(255) DEFAULT NULL,
  `adresse` VARCHAR(255) DEFAULT NULL,
  `date_debut` DATETIME DEFAULT NULL,
  `date_fin` DATETIME DEFAULT NULL,
  `prix` DECIMAL(10,2) DEFAULT NULL,
  `url_logo` VARCHAR(255) DEFAULT NULL,
  PRIMARY KEY (`Id_Festival`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Statut
CREATE TABLE IF NOT EXISTS `Statut` (
  `Id_Statut` INT(11) NOT NULL AUTO_INCREMENT,
  `etat` VARCHAR(50) DEFAULT NULL,
  PRIMARY KEY (`Id_Statut`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Type_Lieu
CREATE TABLE IF NOT EXISTS `Type_Lieu` (
  `id` INT(11) NOT NULL AUTO_INCREMENT,
  `libelle` VARCHAR(100) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Lieu
CREATE TABLE IF NOT EXISTS `Lieu` (
  `Id_Lieu` INT(11) NOT NULL AUTO_INCREMENT,
  `nom_lieu` VARCHAR(255) DEFAULT NULL,
  `adresse` VARCHAR(255) DEFAULT NULL,
  `capacite_max` INT(11) DEFAULT NULL,
  `type_lieu` INT(11) DEFAULT NULL,
  `equipements` TEXT DEFAULT NULL,
  PRIMARY KEY (`Id_Lieu`),
  KEY `fk_lieu_type` (`type_lieu`),
  CONSTRAINT `fk_lieu_type` FOREIGN KEY (`type_lieu`) REFERENCES `Type_Lieu` (`id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Session
CREATE TABLE IF NOT EXISTS `Session` (
  `Id_Session` INT(11) NOT NULL AUTO_INCREMENT,
  `date_` DATETIME DEFAULT NULL,
  `heure_debut` DATETIME DEFAULT NULL,
  `heure_fin` DATETIME DEFAULT NULL,
  `Id_Lieu` INT(11) NOT NULL,
  PRIMARY KEY (`Id_Session`),
  KEY `fk_session_lieu` (`Id_Lieu`),
  CONSTRAINT `fk_session_lieu` FOREIGN KEY (`Id_Lieu`) REFERENCES `Lieu` (`Id_Lieu`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Manifestation
CREATE TABLE IF NOT EXISTS `Manifestation` (
  `Id_Manifestation` INT(11) NOT NULL AUTO_INCREMENT,
  `titre` VARCHAR(255) DEFAULT NULL,
  `resume` TEXT DEFAULT NULL,
  `url_affiche` VARCHAR(255) DEFAULT NULL,
  `public_vise` VARCHAR(100) DEFAULT NULL,
  `jauge_max` INT(11) DEFAULT NULL,
  `est_payante` TINYINT(1) DEFAULT 0,
  `prix` DECIMAL(10,2) DEFAULT NULL,
  `Id_Session` INT(11) NOT NULL,
  PRIMARY KEY (`Id_Manifestation`),
  KEY `fk_manifestation_session` (`Id_Session`),
  CONSTRAINT `fk_manifestation_session` FOREIGN KEY (`Id_Session`) REFERENCES `Session` (`Id_Session`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Concert (héritage de Manifestation)
CREATE TABLE IF NOT EXISTS `Concert` (
  `Id_Manifestation` INT(11) NOT NULL,
  `duree` TIME DEFAULT NULL,
  PRIMARY KEY (`Id_Manifestation`),
  CONSTRAINT `fk_concert_manifestation` FOREIGN KEY (`Id_Manifestation`) REFERENCES `Manifestation` (`Id_Manifestation`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Atelier (héritage de Manifestation)
CREATE TABLE IF NOT EXISTS `Atelier` (
  `Id_Manifestation` INT(11) NOT NULL,
  PRIMARY KEY (`Id_Manifestation`),
  CONSTRAINT `fk_atelier_manifestation` FOREIGN KEY (`Id_Manifestation`) REFERENCES `Manifestation` (`Id_Manifestation`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Conference (héritage de Manifestation)
CREATE TABLE IF NOT EXISTS `Conference` (
  `Id_Manifestation` INT(11) NOT NULL,
  `problematique_debat` TEXT DEFAULT NULL,
  PRIMARY KEY (`Id_Manifestation`),
  CONSTRAINT `fk_conference_manifestation` FOREIGN KEY (`Id_Manifestation`) REFERENCES `Manifestation` (`Id_Manifestation`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Exposition (héritage de Manifestation)
CREATE TABLE IF NOT EXISTS `Exposition` (
  `Id_Manifestation` INT(11) NOT NULL,
  `type_expo` VARCHAR(100) DEFAULT NULL,
  `theme_expo` VARCHAR(255) DEFAULT NULL,
  PRIMARY KEY (`Id_Manifestation`),
  CONSTRAINT `fk_exposition_manifestation` FOREIGN KEY (`Id_Manifestation`) REFERENCES `Manifestation` (`Id_Manifestation`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Reservation
CREATE TABLE IF NOT EXISTS `Reservation` (
  `Id_Reservation` INT(11) NOT NULL AUTO_INCREMENT,
  `date_reservation` DATETIME DEFAULT NULL,
  `mode_obtention` VARCHAR(50) DEFAULT NULL,
  `qr_code` VARCHAR(255) DEFAULT NULL,
  `prix_payer` DECIMAL(10,2) DEFAULT NULL,
  `date_utilisation` DATETIME DEFAULT NULL,
  `Id_Statut` INT(11) NOT NULL,
  `Id_Manifestation` INT(11) DEFAULT NULL,
  `Id_Utilisateur` INT(11) NOT NULL,
  `id_festival` INT(11) DEFAULT NULL,
  `stripe_payment_id` VARCHAR(255) NOT NULL,
  PRIMARY KEY (`Id_Reservation`),
  KEY `fk_reservation_statut` (`Id_Statut`),
  KEY `fk_reservation_manifestation` (`Id_Manifestation`),
  KEY `fk_reservation_utilisateur` (`Id_Utilisateur`),
  KEY `fk_reservation_festival` (`id_festival`),
  CONSTRAINT `fk_reservation_statut` FOREIGN KEY (`Id_Statut`) REFERENCES `Statut` (`Id_Statut`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_reservation_manifestation` FOREIGN KEY (`Id_Manifestation`) REFERENCES `Manifestation` (`Id_Manifestation`) ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `fk_reservation_utilisateur` FOREIGN KEY (`Id_Utilisateur`) REFERENCES `Utilisateur` (`Id_Utilisateur`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_reservation_festival` FOREIGN KEY (`id_festival`) REFERENCES `Festival` (`Id_Festival`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Commande
CREATE TABLE IF NOT EXISTS `Commande` (
  `Id_Commande` INT(11) NOT NULL AUTO_INCREMENT,
  `date_achat` DATETIME DEFAULT NULL,
  `montant_total` DECIMAL(10,2) NOT NULL,
  `Id_Utilisateur` INT(11) NOT NULL,
  PRIMARY KEY (`Id_Commande`),
  KEY `fk_commande_utilisateur` (`Id_Utilisateur`),
  CONSTRAINT `fk_commande_utilisateur` FOREIGN KEY (`Id_Utilisateur`) REFERENCES `Utilisateur` (`Id_Utilisateur`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Avis
CREATE TABLE IF NOT EXISTS `Avis` (
  `Id_Avis` INT(11) NOT NULL AUTO_INCREMENT,
  `note` DECIMAL(3,1) DEFAULT NULL,
  `comm` TEXT DEFAULT NULL,
  `date_creation` DATETIME DEFAULT NULL,
  `statut_moderation` INT(11) DEFAULT NULL,
  `date_moderation` DATETIME DEFAULT NULL,
  `motif_refus` TEXT DEFAULT NULL,
  `Id_Manifestation` INT(11) DEFAULT NULL,
  `Id_Festival` INT(11) DEFAULT NULL,
  `Id_Utilisateur` INT(11) NOT NULL,
  PRIMARY KEY (`Id_Avis`),
  KEY `fk_avis_manifestation` (`Id_Manifestation`),
  KEY `fk_avis_festival` (`Id_Festival`),
  KEY `fk_avis_utilisateur` (`Id_Utilisateur`),
  KEY `fk_avis_statut` (`statut_moderation`),
  CONSTRAINT `fk_avis_manifestation` FOREIGN KEY (`Id_Manifestation`) REFERENCES `Manifestation` (`Id_Manifestation`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_avis_festival` FOREIGN KEY (`Id_Festival`) REFERENCES `Festival` (`Id_Festival`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_avis_utilisateur` FOREIGN KEY (`Id_Utilisateur`) REFERENCES `Utilisateur` (`Id_Utilisateur`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_avis_statut` FOREIGN KEY (`statut_moderation`) REFERENCES `Statut` (`Id_Statut`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Personne
CREATE TABLE IF NOT EXISTS `Personne` (
  `Id_Personne` INT(11) NOT NULL AUTO_INCREMENT,
  `nom` VARCHAR(100) DEFAULT NULL,
  `prenom` VARCHAR(100) DEFAULT NULL,
  `email` VARCHAR(255) DEFAULT NULL,
  `telephone` VARCHAR(20) DEFAULT NULL,
  PRIMARY KEY (`Id_Personne`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Artiste (héritage de Personne)
CREATE TABLE IF NOT EXISTS `Artiste` (
  `Id_Personne` INT(11) NOT NULL,
  `domaine` VARCHAR(100) DEFAULT NULL,
  `url_facebook` VARCHAR(255) DEFAULT NULL,
  `url_site_web` VARCHAR(255) DEFAULT NULL,
  PRIMARY KEY (`Id_Personne`),
  CONSTRAINT `fk_artiste_personne` FOREIGN KEY (`Id_Personne`) REFERENCES `Personne` (`Id_Personne`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Animateur (héritage de Personne)
CREATE TABLE IF NOT EXISTS `Animateur` (
  `Id_Personne` INT(11) NOT NULL,
  `domaine` VARCHAR(100) DEFAULT NULL,
  `experience` INT(11) DEFAULT NULL,
  PRIMARY KEY (`Id_Personne`),
  CONSTRAINT `fk_animateur_personne` FOREIGN KEY (`Id_Personne`) REFERENCES `Personne` (`Id_Personne`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Intervenant (héritage de Personne)
CREATE TABLE IF NOT EXISTS `Intervenant` (
  `Id_Personne` INT(11) NOT NULL,
  `specialite` VARCHAR(100) DEFAULT NULL,
  `organisme` VARCHAR(255) DEFAULT NULL,
  PRIMARY KEY (`Id_Personne`),
  CONSTRAINT `fk_intervenant_personne` FOREIGN KEY (`Id_Personne`) REFERENCES `Personne` (`Id_Personne`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Sponsor
CREATE TABLE IF NOT EXISTS `Sponsor` (
  `Id_Sponsor` INT(11) NOT NULL AUTO_INCREMENT,
  `nom_entreprise` VARCHAR(255) DEFAULT NULL,
  `secteur_act` VARCHAR(100) DEFAULT NULL,
  `contact_nom` VARCHAR(100) DEFAULT NULL,
  `contact_email` VARCHAR(255) DEFAULT NULL,
  `contact_tel` VARCHAR(20) DEFAULT NULL,
  `desc_` TEXT DEFAULT NULL,
  `url_logo` VARCHAR(255) DEFAULT NULL,
  `url_site` VARCHAR(255) DEFAULT NULL,
  PRIMARY KEY (`Id_Sponsor`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Niveau
CREATE TABLE IF NOT EXISTS `Niveau` (
  `Id_Niveau` INT(11) NOT NULL AUTO_INCREMENT,
  `libelle_niveau` VARCHAR(100) DEFAULT NULL,
  `quota_places_offertes` INT(11) DEFAULT NULL,
  PRIMARY KEY (`Id_Niveau`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Partenariat
CREATE TABLE IF NOT EXISTS `Partenariat` (
  `Id_Partenariat` INT(11) NOT NULL AUTO_INCREMENT,
  `montant_contribution` DECIMAL(10,2) DEFAULT NULL,
  `date_signature` DATETIME DEFAULT NULL,
  `Id_Festival` INT(11) DEFAULT NULL,
  `Id_Niveau` INT(11) NOT NULL,
  `Id_Sponsor` INT(11) NOT NULL,
  `Id_Reservation` INT(11) DEFAULT NULL,
  PRIMARY KEY (`Id_Partenariat`),
  KEY `fk_partenariat_festival` (`Id_Festival`),
  KEY `fk_partenariat_niveau` (`Id_Niveau`),
  KEY `fk_partenariat_sponsor` (`Id_Sponsor`),
  KEY `fk_partenariat_reservation` (`Id_Reservation`),
  CONSTRAINT `fk_partenariat_festival` FOREIGN KEY (`Id_Festival`) REFERENCES `Festival` (`Id_Festival`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_partenariat_niveau` FOREIGN KEY (`Id_Niveau`) REFERENCES `Niveau` (`Id_Niveau`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_partenariat_sponsor` FOREIGN KEY (`Id_Sponsor`) REFERENCES `Sponsor` (`Id_Sponsor`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_partenariat_reservation` FOREIGN KEY (`Id_Reservation`) REFERENCES `Reservation` (`Id_Reservation`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table validation_entree
CREATE TABLE IF NOT EXISTS `validation_entree` (
  `Id_Reservation` INT(11) NOT NULL,
  `heure_validation` DATETIME DEFAULT NULL,
  `Id_Staff` INT(11) NOT NULL,
  PRIMARY KEY (`Id_Reservation`),
  KEY `fk_validation_staff` (`Id_Staff`),
  CONSTRAINT `fk_validation_reservation` FOREIGN KEY (`Id_Reservation`) REFERENCES `Reservation` (`Id_Reservation`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_validation_staff` FOREIGN KEY (`Id_Staff`) REFERENCES `Staff` (`Id_Staff`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 2. TABLES D'ASSOCIATION (RELATIONS MANY-TO-MANY)
-- ============================================================

-- Table Appartenir (Festival - Manifestation)
CREATE TABLE IF NOT EXISTS `Appartenir` (
  `Id_Festival` INT(11) NOT NULL,
  `Id_Manifestation` INT(11) NOT NULL,
  PRIMARY KEY (`Id_Festival`, `Id_Manifestation`),
  KEY `fk_appartenir_manifestation` (`Id_Manifestation`),
  CONSTRAINT `fk_appartenir_festival` FOREIGN KEY (`Id_Festival`) REFERENCES `Festival` (`Id_Festival`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_appartenir_manifestation` FOREIGN KEY (`Id_Manifestation`) REFERENCES `Manifestation` (`Id_Manifestation`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Animer (Atelier - Animateur)
CREATE TABLE IF NOT EXISTS `Animer` (
  `Id_Manifestation` INT(11) NOT NULL,
  `Id_Personne` INT(11) NOT NULL,
  PRIMARY KEY (`Id_Manifestation`, `Id_Personne`),
  KEY `fk_animer_animateur` (`Id_Personne`),
  CONSTRAINT `fk_animer_atelier` FOREIGN KEY (`Id_Manifestation`) REFERENCES `Atelier` (`Id_Manifestation`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_animer_animateur` FOREIGN KEY (`Id_Personne`) REFERENCES `Animateur` (`Id_Personne`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Interpreter (Concert - Artiste)
CREATE TABLE IF NOT EXISTS `Interpreter` (
  `Id_Manifestation` INT(11) NOT NULL,
  `Id_Personne` INT(11) NOT NULL,
  PRIMARY KEY (`Id_Manifestation`, `Id_Personne`),
  KEY `fk_interpreter_artiste` (`Id_Personne`),
  CONSTRAINT `fk_interpreter_concert` FOREIGN KEY (`Id_Manifestation`) REFERENCES `Concert` (`Id_Manifestation`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_interpreter_artiste` FOREIGN KEY (`Id_Personne`) REFERENCES `Artiste` (`Id_Personne`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Intervenir (Conference - Intervenant)
CREATE TABLE IF NOT EXISTS `Intervenir` (
  `Id_Manifestation` INT(11) NOT NULL,
  `Id_Personne` INT(11) NOT NULL,
  PRIMARY KEY (`Id_Manifestation`, `Id_Personne`),
  KEY `fk_intervenir_intervenant` (`Id_Personne`),
  CONSTRAINT `fk_intervenir_conference` FOREIGN KEY (`Id_Manifestation`) REFERENCES `Conference` (`Id_Manifestation`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_intervenir_intervenant` FOREIGN KEY (`Id_Personne`) REFERENCES `Intervenant` (`Id_Personne`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Exposer (Exposition - Artiste)
CREATE TABLE IF NOT EXISTS `Exposer` (
  `Id_Manifestation` INT(11) NOT NULL,
  `Id_Personne` INT(11) NOT NULL,
  PRIMARY KEY (`Id_Manifestation`, `Id_Personne`),
  KEY `fk_exposer_artiste` (`Id_Personne`),
  CONSTRAINT `fk_exposer_exposition` FOREIGN KEY (`Id_Manifestation`) REFERENCES `Exposition` (`Id_Manifestation`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_exposer_artiste` FOREIGN KEY (`Id_Personne`) REFERENCES `Artiste` (`Id_Personne`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Creer (Festival - Staff)
CREATE TABLE IF NOT EXISTS `Creer` (
  `Id_Festival` INT(11) NOT NULL,
  `Id_Staff` INT(11) NOT NULL,
  PRIMARY KEY (`Id_Festival`, `Id_Staff`),
  KEY `fk_creer_staff` (`Id_Staff`),
  CONSTRAINT `fk_creer_festival` FOREIGN KEY (`Id_Festival`) REFERENCES `Festival` (`Id_Festival`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_creer_staff` FOREIGN KEY (`Id_Staff`) REFERENCES `Staff` (`Id_Staff`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Sponsoriser (Festival - Sponsor)
CREATE TABLE IF NOT EXISTS `Sponsoriser` (
  `Id_Festival` INT(11) NOT NULL,
  `Id_Sponsor` INT(11) NOT NULL,
  `code_sponsor` VARCHAR(50) NOT NULL,
  `date_utilisation` DATETIME DEFAULT NULL,
  PRIMARY KEY (`Id_Festival`, `Id_Sponsor`, `code_sponsor`),
  KEY `fk_sponsoriser_sponsor` (`Id_Sponsor`),
  CONSTRAINT `fk_sponsoriser_festival` FOREIGN KEY (`Id_Festival`) REFERENCES `Festival` (`Id_Festival`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_sponsoriser_sponsor` FOREIGN KEY (`Id_Sponsor`) REFERENCES `Sponsor` (`Id_Sponsor`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Commande_Reservation (Commande - Reservation)
CREATE TABLE IF NOT EXISTS `Commande_Reservation` (
  `Id_Commande` INT(11) NOT NULL,
  `Id_Reservation` INT(11) NOT NULL,
  PRIMARY KEY (`Id_Commande`, `Id_Reservation`),
  KEY `fk_cr_reservation` (`Id_Reservation`),
  CONSTRAINT `fk_cr_commande` FOREIGN KEY (`Id_Commande`) REFERENCES `Commande` (`Id_Commande`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_cr_reservation` FOREIGN KEY (`Id_Reservation`) REFERENCES `Reservation` (`Id_Reservation`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table Effectuer (Utilisateur - Commande)
CREATE TABLE IF NOT EXISTS `Effectuer` (
  `Id_Utilisateur` INT(11) NOT NULL,
  `Id_Commande` INT(11) NOT NULL,
  PRIMARY KEY (`Id_Utilisateur`, `Id_Commande`),
  KEY `fk_effectuer_commande` (`Id_Commande`),
  CONSTRAINT `fk_effectuer_utilisateur` FOREIGN KEY (`Id_Utilisateur`) REFERENCES `Utilisateur` (`Id_Utilisateur`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_effectuer_commande` FOREIGN KEY (`Id_Commande`) REFERENCES `Commande` (`Id_Commande`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 3. INSERTION DE DONNÉES DE BASE
-- ============================================================

-- Insertion des statuts de base
INSERT INTO `Statut` (`Id_Statut`, `etat`) VALUES
(1, 'En attente'),
(2, 'Validée'),
(3, 'Annulée'),
(4, 'Utilisée'),
(5, 'Expiré'),
(6, 'Approuvé'),
(7, 'Rejeté'),
(8, 'En cours de modération');

-- Insertion des types de lieu
INSERT INTO `Type_Lieu` (`id`, `libelle`) VALUES
(1, 'Salle de spectacle'),
(2, 'Amphithéâtre'),
(3, 'Salle de conférence'),
(4, 'Atelier'),
(5, 'Galerie d\'art'),
(6, 'Espace extérieur'),
(7, 'Auditorium');

-- Insertion des niveaux de partenariat
INSERT INTO `Niveau` (`Id_Niveau`, `libelle_niveau`, `quota_places_offertes`) VALUES
(1, 'Bronze', 10),
(2, 'Argent', 25),
(3, 'Or', 50),
(4, 'Platine', 100),
(5, 'Diamant', 200);

COMMIT;
