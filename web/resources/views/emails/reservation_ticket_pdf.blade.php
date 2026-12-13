<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <style>
        body { font-family: 'Helvetica Neue', Helvetica, Arial, sans-serif; background-color: #f3f4f6; padding: 20px; margin: 0; }
        .ticket-container { max-width: 700px; margin: 0 auto; }
        
        .ticket-wrapper {
            margin-bottom: 25px; 
            box-shadow: 0 4px 10px rgba(0,0,0,0.1); 
            border-radius: 8px; 
            overflow: hidden; 
            background: #fff;
            page-break-inside: avoid;
        }

        .ticket-table { 
            width: 100%; 
            border-spacing: 0;
            border-collapse: collapse;
        }
        
        .ticket-td { padding: 0; vertical-align: top; }
        
        .ticket-left { 
            width: 70%;
            padding: 0; 
            background-color: #fff;
            border-right: 2px dashed #cbd5e1;
            position: relative;
        }

        .ticket-content {
            padding: 25px;
        }
        
        .ticket-right { 
            width: 30%;
            padding: 20px; 
            background-color: #f8fafc; 
            text-align: center; 
            vertical-align: middle;
            position: relative;
        }
        
        .event-title { 
            font-size: 22px; 
            font-weight: 800; 
            color: #1e293b; 
            margin-bottom: 25px; 
            line-height: 1.1; 
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }
        
        .ticket-label {
            font-size: 10px; 
            text-transform: uppercase; 
            color: #94a3b8; 
            font-weight: 700;
            letter-spacing: 0.5px; 
            margin-bottom: 4px;
        }

        .ticket-value {
            font-size: 14px; 
            color: #334155; 
            font-weight: 600;
        }

        .info-cell {
            padding-bottom: 15px;
        }
        
        .qr-placeholder { 
            width: 130px; 
            height: 130px; 
            background-color: #fff; 
            border: 1px solid #e2e8f0;
            color: #cbd5e1; 
            margin: 15px auto;
            text-align: center;
            line-height: 130px;
            font-size: 10px;
            font-weight: bold;
            border-radius: 8px;
        }
        
        .footer { text-align: center; color: #94a3b8; font-size: 11px; margin-top: 30px; }
        
        .header-bar { height: 12px; width: 100%; }
        .logo-text { font-size: 24px; font-weight: 900; color: #e2e8f0; position: absolute; bottom: 20px; right: 20px; transform: rotate(-10deg); z-index: 0; opacity: 0.2; pointer-events: none; }
        .uuid-text { font-size: 8px; color: #94a3b8; margin-top: 5px; font-family: monospace; word-break: break-all; }
    </style>
</head>
<body>
    <div class="ticket-container">
        <h2 style="text-align: center; color: #1e293b; margin-bottom: 30px; text-transform: uppercase; letter-spacing: 1px;">Vos Billets</h2>
        
        @foreach($reservations as $resData)
            @php
                $res = is_array($resData) ? $resData['reservation'] : $resData;
                $price = is_array($resData) ? $resData['prix'] : $res->prix_payer;
                
                $ticketType = is_array($resData) ? $resData['type'] : 'Standard';
                
                $badgeBg = '#e0e7ff';
                $badgeColor = '#4338ca';
                $borderColor = '#3b82f6';
                $stripColor = '#3b82f6';

                if ($type == 'festival' && isset($event->prix)) {
                    $fullPrice = $event->prix;
                    if ($fullPrice > 0) {
                        if (abs($price - $fullPrice) < 0.01) {
                            $ticketType = 'Plein Tarif';
                            $badgeBg = '#f3e8ff';
                            $badgeColor = '#6b21a8';
                            $borderColor = '#9333ea';
                            $stripColor = '#9333ea';
                        } elseif (abs($price - ($fullPrice * 0.8)) < 0.01) {
                            $ticketType = 'Étudiant (-20%)';
                            $badgeBg = '#ccfbf1';
                            $badgeColor = '#115e59';
                            $borderColor = '#14b8a6';
                            $stripColor = '#14b8a6';
                        } elseif (abs($price - ($fullPrice * 0.7)) < 0.01) {
                            $ticketType = 'Enfant (-10 ans)';
                            $badgeBg = '#fce7f3';
                            $badgeColor = '#9d174d';
                            $borderColor = '#ec4899';
                            $stripColor = '#ec4899';
                        }
                    }
                }
                
                if ($type == 'festival') {
                    $title = $event->theme;
                    $date = $event->date_debut ? \Carbon\Carbon::parse($event->date_debut)->format('d/m/Y') : 'Date à confirmer';
                    $location = $event->adresse ?? 'Site du Festival';
                } else {
                    $title = $event->titre;
                    $date = $event->session && $event->session->date_ ? \Carbon\Carbon::parse($event->session->date_)->format('d/m/Y H:i') : 'Date à confirmer';
                    $location = $event->session && $event->session->lieu ? $event->session->lieu->nom_lieu . ', ' . $event->session->lieu->adresse : 'Lieu à confirmer';
                }
                
                // Générer l'URL de validation avec UUID
                $validationUrl = route('ticket.validate', ['uuid' => $res->qr_code]);
            @endphp
            
            <div class="ticket-wrapper">
                <table class="ticket-table">
                    <tr>
                        <td class="ticket-td ticket-left">
                            <div class="header-bar" style="background-color: {{ $stripColor }};"></div>
                            
                            <div class="ticket-content">
                                <span style="display: inline-block; background-color: {{ $badgeBg }}; color: {{ $badgeColor }}; padding: 6px 12px; border-radius: 6px; font-size: 11px; font-weight: 800; text-transform: uppercase; letter-spacing: 0.5px; margin-bottom: 15px;">
                                    {{ $ticketType }}
                                </span>
                                
                                <div class="event-title">{{ $title }}</div>
                                
                                <table style="width: 100%;">
                                    <tr>
                                        <td class="info-cell" style="width: 50%;">
                                            <div class="ticket-label">Date</div>
                                            <div class="ticket-value">{{ $date }}</div>
                                        </td>
                                        <td class="info-cell">
                                            <div class="ticket-label">Lieu</div>
                                            <div class="ticket-value">{{ $location }}</div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="info-cell">
                                            <div class="ticket-label">Détenteur</div>
                                            <div class="ticket-value">{{ $user->nom }} {{ $user->prenom }}</div>
                                        </td>
                                        <td class="info-cell">
                                            <div class="ticket-label">Référence</div>
                                            <div class="ticket-value" style="font-family: monospace; letter-spacing: 1px;">#{{ $res->Id_Reservation }}</div>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div class="logo-text">TICKET</div>
                        </td>
                        
                        <td class="ticket-td ticket-right">
                            <div style="position: absolute; top:0; left:0; right:0; height: 12px; background-color: {{ $stripColor }}; opacity: 0.3;"></div>

                            <div class="qr-placeholder">
                                @if(isset($hasGd) && $hasGd)
                                    <img src="https://api.qrserver.com/v1/create-qr-code/?size=150x150&data={{ urlencode($validationUrl) }}" alt="QR Code" style="width: 100%; height: 100%; object-fit: contain;">
                                @else
                                    <div style="padding-top: 40px; font-size: 10px; color: #94a3b8;">Image non disponible<br>(Extension GD requise)</div>
                                @endif
                            </div>
                            <div class="uuid-text">{{ substr($res->qr_code, 0, 13) }}...</div>
                            <div style="color: {{ $stripColor }}; font-weight: 800; font-size: 14px; margin-top: 10px; letter-spacing: 1px;">ADMIT ONE</div>
                            <div style="font-size: 10px; color: #94a3b8; margin-top: 5px;">Ce billet est unique</div>
                        </td>
                    </tr>
                </table>
            </div>
        @endforeach

        <div class="footer">
            <p>Confirmation de réservation.<br>Veuillez présenter ce document à l'entrée.</p>
        </div>
    </div>
</body>
</html>