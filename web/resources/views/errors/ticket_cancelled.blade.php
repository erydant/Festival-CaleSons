<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Ticket Annulé</title>
</head>
<body style="font-family: sans-serif; display: flex; justify-content: center; align-items: center; min-height: 100vh; margin: 0; background-color: #f3f4f6;">
    <div style='background-color: #fff7ed; color: #c2410c; padding: 40px; text-align: center; margin: 20px; border-radius: 8px; border: 2px solid #fb923c; max-width: 500px; width: 100%; box-shadow: 0 4px 6px rgba(0,0,0,0.1);'>
        <h1 style='font-size: 3rem; margin-bottom: 20px; margin-top: 0;'>⚠️ ANNULÉ</h1>
        <h2 style='margin-top:0; font-size: 1.5rem;'>TICKET ANNULÉ</h2>
        <p style='font-size: 1.2rem;'>Ce ticket a été annulé et ne peut pas être utilisé.</p>
        @if(isset($reservation))
            <p>Référence: #{{ $reservation->Id_Reservation }}</p>
        @endif
        <div style="margin-top: 30px;">
            @if(isset($uuid))
                <a href="{{ route('ticket.validate', ['uuid' => $uuid]) }}" style="text-decoration: none; color: #c2410c; border: 1px solid #c2410c; padding: 10px 20px; border-radius: 5px; font-weight: bold; background-color: white;">Retour</a>
            @else
                <a href="/" style="text-decoration: none; background-color: #c2410c; color: white; padding: 10px 20px; border-radius: 5px; font-weight: bold;">Retour à l'accueil</a>
            @endif
        </div>
    </div>
</body>
</html>
