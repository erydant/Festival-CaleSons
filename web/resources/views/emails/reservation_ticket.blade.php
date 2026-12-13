@include('emails.layouts.header', ['title' => 'Vos Billets de Réservation'])

<div style="max-width:600px;margin:0 auto;color:#334155;font-size:15px;line-height:1.5;">
    <h2 style="color:#111827;margin-top:0;text-align:center;">Vos Billets de Réservation</h2>

    @foreach($reservations as $resData)
        @php
            $res = is_array($resData) ? $resData['reservation'] : $resData;
            $ticketType = is_array($resData) ? $resData['type'] : 'Standard';
            $price = is_array($resData) ? $resData['prix'] : $res->prix_payer;

            if ($type == 'festival') {
                $title = $event->theme;
                $date = $event->date_debut ? \Carbon\Carbon::parse($event->date_debut)->format('d/m/Y') : 'Date à confirmer';
                $location = $event->adresse ?? 'Site du Festival';
            } else {
                $title = $event->titre;
                $date = $event->session && $event->session->date_ ? \Carbon\Carbon::parse($event->session->date_)->format('d/m/Y H:i') : 'Date à confirmer';
                $location = $event->session && $event->session->lieu ? $event->session->lieu->nom_lieu . ', ' . $event->session->lieu->adresse : 'Lieu à confirmer';
            }
        @endphp

        <div style="background:#ffffff;border-radius:8px;overflow:hidden;margin-bottom:18px;display:flex;border:1px solid #e5e7eb;">
            <div style="padding:18px;flex:1;border-right:2px dashed #e6edf7;position:relative;">
                <div style="display:inline-block;background:linear-gradient(90deg,#e6f0ff,#dbeafe);color:#2563eb;padding:6px 10px;border-radius:6px;font-weight:700;text-transform:uppercase;font-size:12px;margin-bottom:10px;">{{ $ticketType }}</div>
                <div style="font-size:18px;font-weight:700;color:#111827;margin-bottom:6px;">{{ $title }}</div>

                <div style="margin-top:8px;color:#475569;font-size:14px;">
                    <div style="margin-bottom:6px;"><strong style="width:90px;display:inline-block;color:#374151;">Date :</strong> {{ $date }}</div>
                    <div style="margin-bottom:6px;"><strong style="width:90px;display:inline-block;color:#374151;">Lieu :</strong> {{ $location }}</div>
                    <div style="margin-bottom:6px;"><strong style="width:90px;display:inline-block;color:#374151;">Détenteur :</strong> {{ $user->nom }} {{ $user->prenom }}</div>
                    <div><strong style="width:90px;display:inline-block;color:#374151;">Référence :</strong> #{{ $res->Id_Reservation }}</div>
                </div>
            </div>

            <div style="width:140px;padding:14px;background:#f8fafc;display:flex;flex-direction:column;justify-content:center;align-items:center;text-align:center;">
                <div style="width:100px;height:100px;background:#e5e7eb;border-radius:6px;display:flex;align-items:center;justify-content:center;color:#6b7280;margin-bottom:10px;">QR Code<br/>(À venir)</div>
                <div style="font-size:20px;font-weight:700;color:#0f172a;margin-bottom:6px;">{{ number_format($price,2) }} €</div>
                <div style="font-size:11px;color:#9aa3b2;">ADMIT ONE</div>
            </div>
        </div>
    @endforeach

    <div style="text-align:center;color:#6b7280;font-size:13px;margin-top:12px;">Cet e-mail tient lieu de confirmation de réservation. Présentez vos billets à l'entrée (mobile ou imprimé).</div>
</div>

@include('emails.layouts.footer')
