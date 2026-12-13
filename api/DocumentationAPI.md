# API Calesons Festival - Documentation

## Bienvenue!

Votre API est maintenant documentée avec **Swagger/OpenAPI**.

### Accès à la Documentation

**Interface Swagger UI**: [http://localhost:8000/api/documentation](http://localhost:8000/api/documentation)

### Endpoints Documentés

L'API propose les fonctionnalités suivantes :

#### Authentification
- `POST /api/connexion` - Connexion utilisateur
- `POST /api/inscription` - Inscription nouvel utilisateur

#### Festivals
- `GET /api/festivals` - Lister tous les festivals
- `GET /api/festival/{idfestival}/manifestations` - Manifestations d'un festival

#### Manifestations
- `GET /api/manifestation/{idmanifestation}` - Détails d'une manifestation

#### Réservations (authentifiées)
- `POST /api/reserver` - Créer une réservation
- `GET /api/reservations/{iduser}` - Mes réservations
- `DELETE /api/reservation/{idreservation}` - Annuler une réservation
- `GET /api/reservation/{idreservation}/qrcode` - QR code de réservation

#### Utilisateurs (authentifiés)
- `GET /api/profil/{iduser}` - Mon profil
- `PUT /api/profil/{iduser}` - Mettre à jour mon profil
- `POST /api/supprimer-compte` - Supprimer mon compte

#### Commentaires (authentifiés)
- `POST /api/commentaire` - Poster un commentaire
- `GET /api/manifestation/{idmanifestation}/commentaires` - Lire les commentaires

### Authentification

L'API utilise **Sanctum** pour l'authentification par Bearer Token.

```
Authorization: Bearer YOUR_TOKEN_HERE
```

### Fichiers de Configuration

- **Documentation JSON**: `storage/api-docs/api-docs.json`
- **Documentation YAML**: `storage/api-docs/api-docs.yaml`
- **Config Swagger**: `config/l5-swagger.php`

### Outils Utilisés

- **l5-swagger** - Intégration Swagger pour Laravel
- **Sanctum** - Authentification par token API
- **OpenAPI 3.0.0** - Spécification d'API

---

**Version API**: 1.0.0  
**Dernière mise à jour**: 30 janvier 2026
