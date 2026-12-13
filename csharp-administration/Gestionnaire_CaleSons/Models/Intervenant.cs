using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Intervenant
{
    public int Id_Personne { get; set; }

    public string? specialite { get; set; }

    public string? organisme { get; set; }

    public virtual Personne Id_PersonneNavigation { get; set; } = null!;

    public virtual ICollection<Conference> Id_Manifestations { get; set; } = new List<Conference>();
}
