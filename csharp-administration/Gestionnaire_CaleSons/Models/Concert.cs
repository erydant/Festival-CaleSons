using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Concert
{
    public int Id_Manifestation { get; set; }

    public TimeOnly? duree { get; set; }

    public virtual Manifestation Id_ManifestationNavigation { get; set; } = null!;

    public virtual ICollection<Artiste> Id_Personnes { get; set; } = new List<Artiste>();
}
