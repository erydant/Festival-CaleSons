# Gestionnaire CaleSons

Application de gestion complète pour les festivals et événements, développée en C# avec Windows Forms.

## 📋 Description

**Gestionnaire CaleSons** est une application desktop permettant de gérer tous les aspects d'un festival ou d'une série d'événements (concerts, conférences, ateliers, expositions, etc.). Elle offre une interface intuitive pour administrer les manifestations, les participants, les sponsors, les lieux et bien d'autres éléments.

## 🎯 Fonctionnalités principales

### Gestion des Manifestations
- Création et modification de festivals, concerts, conférences, ateliers et expositions
- Gestion des tarifs et réservations
- Suivi des validations d'entrée

### Gestion des Personnes
- Répertoire complet des artistes, animateurs et intervenants
- Gestion des participants et du staff
- Historique des sessions utilisateur

### Gestion Administrative
- Système d'utilisateurs et de rôles avec authentification sécurisée (BCrypt)
- Gestion des sponsors et partenariats
- Gestion des lieux et leurs caractéristiques
- Actualités et modération des avis

### Fonctionnalités Avancées
- Dashboard statistiques et résumés de festival
- Stockage d'images sur AWS S3
- Système de notification par email (MailKit)
- Tokens de réinitialisation de mot de passe
- Gestion hiérarchisée des utilisateurs (Admin, Manager, User, etc.)

## 💻 Technologies utilisées

- **Framework**: .NET 10.0 Windows Forms
- **Base de données**: MySQL avec Entity Framework Core 9.0
- **Authentification**: BCrypt.Net-Next
- **Stockage Cloud**: AWS S3
- **Email**: MailKit
- **Visualisation**: WinForms DataVisualization
- **WebView**: Microsoft.Web.WebView2

## 📁 Structure du projet

```
Gestionnaire_CaleSons/
├── Data/
│   └── AppDbContext.cs              # Configuration Entity Framework
├── Models/                          # Entités de la base de données
│   ├── Festival, Manifestation, Concert, Conference, etc.
│   ├── Utilisateur, Role, Staff
│   ├── Sponsor, Partenariat
│   ├── Reservation, Commande
│   └── ...
├── Services/                        # Services métier
│   ├── AuthenticationService.cs     # Gestion de l'authentification
│   └── ImageUploadService.cs        # Gestion des uploads AWS S3
├── Utils/                           # Utilitaires
├── Resources/                       # Assets et ressources
├── [*UserControl.cs]               # Interfaces utilisateur
│   ├── AccueilUserControl.cs
│   ├── Dashboard.cs
│   ├── GestionFestivalesUserControl.cs
│   ├── GestionPersonnesUserControl.cs
│   ├── GestionSponsorsUserControl.cs
│   └── ...
├── Connexion.cs                     # Interface de connexion
└── Program.cs                       # Point d'entrée
```

### Modèles principaux
- **Festival** : Festival principal
- **Manifestation** : Événements (Concert, Conference, Atelier, Exposition, etc.)
- **Utilisateur** : Système d'utilisateurs avec authentification
- **Personne** : Artiste, Animateur, Intervenant, Staff
- **Sponsor** : Gestion des sponsors et partenariats
- **Lieu** : Lieux de l'événement avec types
- **Reservation** & **Commande** : Gestion des tickets
- **Avi** : Système d'avis et commentaires (avec modération)

## 🚀 Installation et démarrage

### Prérequis
- .NET 10.0 SDK
- MySQL Server
- Credentials AWS S3 (optionnel, pour le stockage d'images)
- Visual Studio 2022+ ou VS Code avec C# Dev Kit

### Étapes d'installation

1. **Cloner le repository**
   ```bash
   git clone <url-du-repo>
   cd Gestionnaire_CaleSons
   ```

2. **Configurer la base de données**
   - Créer une base de données MySQL
   - Configurer la chaîne de connexion dans `Data/AppDbContext.cs`

3. **Restaurer les dépendances**
   ```bash
   dotnet restore
   ```

4. **Appliquer les migrations**
   ```bash
   dotnet ef database update
   ```

5. **Compiler et lancer**
   ```bash
   dotnet run
   ```

## 🔐 Authentification

L'application utilise un système d'authentification sécurisé :
- **Chiffrement des mots de passe** : BCrypt.Net-Next
- **Rôles et permissions** : Admin, Manager, User, etc.
- **Tokens de réinitialisation** : Pour les mots de passe oubliés
- **Sessions utilisateur** : Historique des connexions

## ☁️ Configuration AWS S3

Pour le stockage d'images :
1. Configurer vos credentials AWS
2. Définir le bucket S3 dans `ImageUploadService.cs`
3. Les images seront automatiquement uploadées au cloud

## 📧 Configuration Email

Pour les notifications par email :
1. Configurer les paramètres SMTP dans `AuthenticationService.cs`
2. Les emails de réinitialisation de mot de passe seront envoyés automatiquement

## 🛠️ Architecture

### Couches

```
Interface Utilisateur (UserControls & Forms)
           ↓
Services & Logique Métier
           ↓
Models (Entités)
           ↓
Entity Framework Core / MySQL
```

### Modèle de données

L'application utilise Entity Framework Core pour l'accès aux données avec une architecture orientée domaine :
- Relations one-to-many et many-to-many
- Migrations pour la gestion du schéma
- Migrations nommées pour la traçabilité

## 📝 Fichiers de configuration principaux

- `Gestionnaire_CaleSons.csproj` : Configuration du projet .NET
- `Data/AppDbContext.cs` : Configuration Entity Framework et base de données
- `Program.cs` : Point d'entrée et initialisation

## 🤝 Contribution

Pour contribuer au projet :
1. Créer une branche pour votre fonctionnalité
2. Respecter la structure de code existante
3. Tester les changements avec la base de données
4. Soumettre une pull request

## 📄 Licence

À définir

## 👥 Auteur

Développé dans le cadre du projet CaleSons

---

**Dernière mise à jour** : Février 2026
