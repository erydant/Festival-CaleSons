@include('emails.layouts.header', ['title' => 'Annulation de réservation'])

<div style="max-width:600px;margin:0 auto;color:#334155;font-size:15px;line-height:1.5;">
    <h2 style="color:#111827;margin-top:0;">Annulation confirmée</h2>
    <p>Bonjour {{ $user->prenom }} {{ $user->nom }},</p>

    <p>Votre réservation #{{ $reservation->Id_Reservation }} a bien été annulée.</p>

    <p>Conformément à notre politique d'annulation, un remboursement de <strong>{{ number_format($refundAmount, 2, ',', ' ') }} €</strong> a été initié.</p>

    <p>Le remboursement devrait apparaître sur votre compte bancaire dans un délai de 5 à 10 jours ouvrés.</p>

    <p>Cordialement,<br>L'équipe.</p>
</div>

@include('emails.layouts.footer')
