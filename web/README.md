# Festival Management System

Plateforme de gestion complète pour les festivals, concerts, expositions et réservations.

## À Propos du Projet

Ce projet est une application web Laravel développée pour faciliter la gestion des grands événements culturels. Elle permet :

- **Gestion des festivals** : Création et suivi des festivals
- **Gestion des manifestations** : Concerts, conférences, ateliers et expositions
- **Réservations** : Système de réservation avec gestion des places
- **Utilisateurs** : Système d'authentification (utilisateur uniquement)
- **Sponsors et Partenaires** : sponsors et partenariats affichés
- **Emailing** : Notifications et confirmations par email
- **Validation des entrées** : Système de scan et validation des tickets

## Prérequis

- PHP 8.0+
- Composer
- Node.js et npm
- Docker (optionnel)
- Base de données (MySQL/PostgreSQL)

## Installation

### 1. Cloner le projet et installer les dépendances

```bash
git clone <repository-url>
cd ap4_laravel
composer install
npm install
```

### 2. Configuration de l'environnement

```bash
cp .env.example .env
php artisan key:generate
```

### 3. Configuration de la base de données

Éditer le fichier `.env` avec vos paramètres de base de données :

```
DB_CONNECTION=mysql
DB_HOST=127.0.0.1
DB_PORT=3306
DB_DATABASE=
DB_USERNAME=
DB_PASSWORD=
```

### 4. Exécuter les migrations

```bash
php artisan migrate
php artisan db:seed
```

### 5. Créer les liens de stockage

```bash
php artisan storage:link
```

### 6. Compiler les assets

```bash
npm run dev
```

## Utilisation en Développement

### Démarrage du serveur Laravel

```bash
php artisan serve
```

Le serveur sera disponible sur `http://localhost:8000`

### Compiler les assets avec Vite

```bash
npm run dev
```

Pour la production :
```bash
npm run build
```

## Utilisation avec Docker

```bash
docker build -t ap4-festival .
docker run -p 8000:80 ap4-festival
```

## Structure du Projet

```
app/
  ├── Console/          # Commandes Artisan personnalisées
  ├── Mail/             # Classes de mailing
  ├── Models/           # Modèles Eloquent
  ├── Http/
  │   ├── Controllers/  # Contrôleurs
  │   └── Requests/     # FormRequest validées
  └── Providers/        # Service providers

database/
  ├── migrations/       # Migrations de base de données
  └── seeders/          # Seeders

resources/
  ├── views/            # Templates Blade
  ├── css/              # Styles Tailwind CSS
  └── js/               # JavaScript avec Vite

routes/
  ├── web.php           # Routes web
  ├── auth.php          # Routes d'authentification
  └── console.php       # Routes console
```

## Modèles Principaux

- **Festival** : Gestion des festivals
- **Manifestation** : Événements du festival (Concert, Conference, Atelier, Exposition)
- **Reservation** : Réservations de participants
- **User** : Utilisateurs du système
- **Staff** : Membres du staff
- **Animateur** : Animateurs des ateliers
- **Intervenant** : Intervenants des conférences
- **Sponsor** : Sponsors et partenaires
- **Lieu** : Lieux d'accueil des événements
- **Partenariat** : Gestion des partenaires

## Fonctionnalités Clés

### 🔐 Authentification
Système d'authentification complet avec breeze

### 📧 Mailing
- Confirmation de réservation
- Annulation de réservation
- Demande d'avis

### 🎫 Validation des Entrées
Système de validation des tickets avec code de scan

### 📊 Base de Données
Schéma relationnel complet - voir `database_schema.sql`

### 🎨 Interface Responsive
Interface développée avec Tailwind CSS et Vite

## Tests

```bash
php artisan test
```

Avec PHPUnit :
```bash
./vendor/bin/phpunit
```

## Configuration Supplémentaire

### Mail
Configurer vos paramètres email dans `.env` :
```
MAIL_MAILER=smtp
MAIL_HOST=smtp.mailtrap.io
MAIL_PORT=587
MAIL_USERNAME=
MAIL_PASSWORD=
MAIL_FROM_ADDRESS=
MAIL_FROM_NAME=
```

### Session
La session est configurée pour utiliser le fichier par défaut. Modifiable dans `config/session.php`

### Logs
Les logs sont stockés dans `storage/logs/`. Consulter `config/logging.php` pour la configuration.

## Commandes Artisan Utiles

```bash
# Lancer les migrations
php artisan migrate

# Restaurer la base de données
php artisan migrate:reset

# Remplir la base de données avec des données de test
php artisan db:seed

# Créer un administrateur (si available)
php artisan make:user

# Nettoyer les caches
php artisan cache:clear
php artisan config:clear
php artisan view:clear
```

## Dépannage

### Les assets ne se chargent pas
```bash
npm run dev
# Ou en production :
npm run build
```

### Problèmes de permissions du stockage
```bash
chmod -R 775 storage bootstrap/cache
```

### Erreur de connexion à la base de données
Vérifier que :
- Le fichier `.env` est correctement configuré
- Le serveur de base de données est accessible
- Les paramètres de connexion sont corrects

## Support et Documentation

- [Documentation Laravel](https://laravel.com/docs)
- [Tailwind CSS](https://tailwindcss.com)
- [Vite](https://vitejs.dev)
- [Laravel Eloquent](https://laravel.com/docs/eloquent)

## License

Ce projet est fourni à titre éducatif.
