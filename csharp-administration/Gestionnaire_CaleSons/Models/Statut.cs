using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Statut
{
    public int Id_Statut { get; set; }

    public string? etat { get; set; }

    public virtual ICollection<Avi> Avis { get; set; } = new List<Avi>();

    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
