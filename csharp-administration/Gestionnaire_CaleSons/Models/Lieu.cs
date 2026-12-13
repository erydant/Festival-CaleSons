using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Lieu
{
    public int Id_Lieu { get; set; }

    public string? nom_lieu { get; set; }

    public string? adresse { get; set; }

    public int? capacite_max { get; set; }

    public int? type_lieu { get; set; }

    public string? equipements { get; set; }

    public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();

    public virtual Type_Lieu? type_lieuNavigation { get; set; }
}
