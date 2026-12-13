using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Partenariat
{
    public int Id_Partenariat { get; set; }

    public decimal? montant_contribution { get; set; }

    public DateTime? date_signature { get; set; }

    public int? Id_Festival { get; set; }

    public int Id_Niveau { get; set; }

    public int Id_Sponsor { get; set; }

    public int? Id_Reservation { get; set; }

    public virtual Festival? Id_FestivalNavigation { get; set; }

    public virtual Niveau Id_NiveauNavigation { get; set; } = null!;

    public virtual Reservation? Id_ReservationNavigation { get; set; }

    public virtual Sponsor Id_SponsorNavigation { get; set; } = null!;
}
