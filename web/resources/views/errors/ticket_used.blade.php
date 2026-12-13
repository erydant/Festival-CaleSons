<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Ticket Déjà Utilisé</title>
</head>
<body style="font-family: sans-serif; display: flex; justify-content: center; align-items: center; min-height: 100vh; margin: 0; background-color: #f3f4f6;">
    <div style='background-color: #fee2e2; color: #b91c1c; padding: 40px; text-align: center; margin: 20px; border-radius: 8px; border: 2px solid #ef4444; max-width: 500px; width: 100%; box-shadow: 0 4px 6px rgba(0,0,0,0.1);'>
        <h1 style='font-size: 3rem; margin-bottom: 20px; margin-top: 0;'>❌ STOP</h1>
        <h2 style='margin-top:0; font-size: 1.5rem;'>TICKET DÉJÀ UTILISÉ</h2>
        <p style='font-size: 1.2rem;'>Validé le : {{ $reservation->date_utilisation->format('d/m/Y à H:i') }}</p>
        <p>Référence: #{{ $reservation->Id_Reservation }}</p>
        <div style="margin-top: 30px;">
            <a href="{{ route('ticket.validate', ['uuid' => $uuid]) }}" style="text-decoration: none; color: #b91c1c; border: 1px solid #b91c1c; padding: 10px 20px; border-radius: 5px; font-weight: bold; background-color: white;">Retour</a>
        </div>
    </div>
</body>
</html>
