using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Festival
{
    public int Id_Festival { get; set; }

    public short? annee { get; set; }

    public string? theme { get; set; }

    public string? adresse { get; set; }

    public DateOnly? date_debut { get; set; }

    public DateOnly? date_fin { get; set; }

    public decimal? prix { get; set; }

    public string? url_logo { get; set; }

    public virtual ICollection<Avi> Avis { get; set; } = new List<Avi>();

    public virtual ICollection<Partenariat> Partenariats { get; set; } = new List<Partenariat>();

    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    public virtual ICollection<Sponsoriser> Sponsorisers { get; set; } = new List<Sponsoriser>();

    public virtual ICollection<Manifestation> Id_Manifestations { get; set; } = new List<Manifestation>();

    public virtual ICollection<Staff> Id_Staffs { get; set; } = new List<Staff>();
}
