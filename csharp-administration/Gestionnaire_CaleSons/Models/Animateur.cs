using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Animateur
{
    public int Id_Personne { get; set; }

    public string? domaine { get; set; }

    public int? experience { get; set; }

    public virtual Personne Id_PersonneNavigation { get; set; } = null!;

    public virtual ICollection<Atelier> Id_Manifestations { get; set; } = new List<Atelier>();
}
