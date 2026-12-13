using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Exposition
{
    public int Id_Manifestation { get; set; }

    public string? type_expo { get; set; }

    public string? theme_expo { get; set; }

    public virtual Manifestation Id_ManifestationNavigation { get; set; } = null!;

    public virtual ICollection<Artiste> Id_Personnes { get; set; } = new List<Artiste>();
}
