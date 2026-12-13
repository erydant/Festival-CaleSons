<?php

namespace App\Mail;

use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Mail\Mailable;
use Illuminate\Mail\Mailables\Content;
use Illuminate\Mail\Mailables\Envelope;
use Illuminate\Queue\SerializesModels;

class ReservationTicket extends Mailable
{
    use Queueable, SerializesModels;

    public $reservations;
    public $event;
    public $user;
    public $type;

    /**
     * Create a new message instance.
     */
    public function __construct($reservations, $event, $user, $type)
    {
        $this->reservations = $reservations;
        $this->event = $event;
        $this->user = $user;
        $this->type = $type;
    }

    /**
     * Get the message envelope.
     */
    public function envelope(): Envelope
    {
        $eventName = $this->type == 'festival' ? $this->event->nom : $this->event->intitule;
        return new Envelope(
            subject: 'Vos Billets - ' . $eventName,
        );
    }

    /**
     * Get the message content definition.
     */
    public function content(): Content
    {
        return new Content(
            view: 'emails.reservation_confirmed',
        );
    }

    /**
     * Get the attachments for the message.
     *
     * @return array<int, \Illuminate\Mail\Mailables\Attachment>
     */
    public function attachments(): array
    {
        $hasGd = extension_loaded('gd');
        
        $pdf = \Barryvdh\DomPDF\Facade\Pdf::loadView('emails.reservation_ticket_pdf', [
            'reservations' => $this->reservations,
            'event' => $this->event,
            'user' => $this->user,
            'type' => $this->type,
            'hasGd' => $hasGd,
        ]);

        $pdf->setOption(['isRemoteEnabled' => true]);

        return [
            \Illuminate\Mail\Mailables\Attachment::fromData(fn () => $pdf->output(), 'billets.pdf')
                ->withMime('application/pdf'),
        ];
    }
}
