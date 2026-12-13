@include('emails.layouts.header', ['title' => 'Confirmation de réservation'])

<div style="max-width:600px;margin:0 auto;color:#334155;font-size:15px;line-height:1.5;">
    <h2 style="color:#111827;margin-top:0;">Merci pour votre commande !</h2>
    <p>Bonjour {{ $user->prenom }} {{ $user->nom }},</p>
    <p>Votre réservation a bien été enregistrée.</p>
    <p>Veuillez trouver vos billets en pièce jointe de cet email.</p>
    <p>À bientôt !</p>
</div>

@include('emails.layouts.footer')
