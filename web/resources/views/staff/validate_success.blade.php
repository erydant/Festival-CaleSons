<!DOCTYPE html>
<html lang="fr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Billet Validé</title>
</head>
<body style="display: flex; justify-content: center; align-items: center; min-height: 100vh; margin: 0; font-family: sans-serif;">
    <div style='background-color: #dcfce7; color: #15803d; padding: 20px; text-align: center; border-radius: 8px; border: 2px solid #22c55e; max-width: 600px; width: 100%;'>
        <h1 style='font-size: 3rem; margin-bottom: 10px;'>✅ VALIDE</h1>
        <h2 style='margin-top:0;'>ENTRÉE AUTORISÉE</h2>
        <p style='font-size: 1.2rem;'>Bienvenue {{ $reservation->utilisateur->prenom }} {{ $reservation->utilisateur->nom }}</p>
        <p>Référence: #{{ $reservation->Id_Reservation }}</p>
        <p>UUID: {{ substr($uuid, 0, 8) }}...</p>
         <br>
         <a href='{{ route('ticket.validate', ['uuid' => $uuid]) }}' style='display: inline-block; text-decoration:none; color:#15803d; border:1px solid #15803d; padding:10px; border-radius:5px; margin-top: 15px;'>Retour</a>
    </div>
</body>
</html>
