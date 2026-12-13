@include('emails.layouts.header', ['title' => 'Donnez votre avis'])

<div style="max-width:600px;margin:0 auto;color:#334155;font-size:15px;line-height:1.5;">
    <h2 style="color:#111827;margin-top:0;text-align:center;">Merci d'avoir participé au festival !</h2>

    <p>Bonjour {{ $user->prenom }},</p>

    <p>Le festival <strong>{{ $festival->theme }}</strong> vient de se terminer et nous espérons que vous avez passé un excellent moment en notre compagnie !</p>

    <p>Votre opinion compte énormément pour nous. Aidez-nous à nous améliorer pour la prochaine édition en partageant votre expérience.</p>

    <div style="text-align:center;margin:24px 0;">
        <a href="{{ route('festival.detail', ['id' => $festival->Id_Festival]) }}#avis" style="background-color:#2563eb;color:#ffffff;padding:12px 22px;text-decoration:none;border-radius:6px;font-weight:700;">Laisser un avis</a>
    </div>

    <p style="color:#718096;text-align:center;font-size:13px;">Merci pour votre contribution !<br>L'équipe du Festival Cale Sons</p>
</div>

@include('emails.layouts.footer')
