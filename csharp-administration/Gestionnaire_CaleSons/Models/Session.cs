using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Session
{
    public int Id_Session { get; set; }

    public DateOnly? date_ { get; set; }

    public TimeOnly? heure_debut { get; set; }

    public TimeOnly? heure_fin { get; set; }

    public int Id_Lieu { get; set; }

    public virtual Lieu Id_LieuNavigation { get; set; } = null!;

    public virtual ICollection<Manifestation> Manifestations { get; set; } = new List<Manifestation>();
}
