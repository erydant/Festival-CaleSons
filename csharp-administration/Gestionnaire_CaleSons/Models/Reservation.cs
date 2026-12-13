using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Reservation
{
    public int Id_Reservation { get; set; }

    public DateTime? date_reservation { get; set; }

    public string? mode_obtention { get; set; }

    public string? qr_code { get; set; }

    public decimal? prix_payer { get; set; }

    public DateTime? date_utilisation { get; set; }

    public int Id_Statut { get; set; }

    public int? Id_Manifestation { get; set; }

    public int Id_Utilisateur { get; set; }

    public int? id_festival { get; set; }

    public string? stripe_payment_id { get; set; }

    public virtual Manifestation? Id_ManifestationNavigation { get; set; }

    public virtual Statut Id_StatutNavigation { get; set; } = null!;

    public virtual Utilisateur Id_UtilisateurNavigation { get; set; } = null!;

    public virtual ICollection<Partenariat> Partenariats { get; set; } = new List<Partenariat>();

    public virtual Festival? id_festivalNavigation { get; set; }

    public virtual validation_entree? validation_entree { get; set; }

    public virtual ICollection<Commande> Id_Commandes { get; set; } = new List<Commande>();
}
