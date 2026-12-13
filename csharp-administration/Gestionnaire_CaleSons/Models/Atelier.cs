using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Atelier
{
    public int Id_Manifestation { get; set; }

    public virtual Manifestation Id_ManifestationNavigation { get; set; } = null!;

    public virtual ICollection<Animateur> Id_Personnes { get; set; } = new List<Animateur>();
}
