using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Conference
{
    public int Id_Manifestation { get; set; }

    public string? problematique_debat { get; set; }

    public virtual Manifestation Id_ManifestationNavigation { get; set; } = null!;

    public virtual ICollection<Intervenant> Id_Personnes { get; set; } = new List<Intervenant>();
}
