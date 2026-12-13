using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Manifestation
{
    public int Id_Manifestation { get; set; }

    public string? titre { get; set; }

    public string? resume { get; set; }

    public string? url_affiche { get; set; }

    public string? public_vise { get; set; }

    public int? jauge_max { get; set; }

    public bool? est_payante { get; set; }

    public decimal? prix { get; set; }

    public int Id_Session { get; set; }

    public virtual Atelier? Atelier { get; set; }

    public virtual ICollection<Avi> Avis { get; set; } = new List<Avi>();

    public virtual Concert? Concert { get; set; }

    public virtual Conference? Conference { get; set; }

    public virtual Exposition? Exposition { get; set; }

    public virtual Session Id_SessionNavigation { get; set; } = null!;

    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    public virtual ICollection<Festival> Id_Festivals { get; set; } = new List<Festival>();
}
