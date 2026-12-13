using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Staff
{
    public int Id_Staff { get; set; }

    public string? nom { get; set; }

    public string? prenom { get; set; }

    public string? email { get; set; }

    public string? telephone { get; set; }

    public string? mdp { get; set; }

    public int role { get; set; }

    public virtual ICollection<actualiter> actualiters { get; set; } = new List<actualiter>();

    public virtual Role roleNavigation { get; set; } = null!;

    public virtual ICollection<validation_entree> validation_entrees { get; set; } = new List<validation_entree>();

    public virtual ICollection<Festival> Id_Festivals { get; set; } = new List<Festival>();
}
