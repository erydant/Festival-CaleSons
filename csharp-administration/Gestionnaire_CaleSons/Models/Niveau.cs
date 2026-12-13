using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Niveau
{
    public int Id_Niveau { get; set; }

    public string? libelle_niveau { get; set; }

    public int? quota_places_offertes { get; set; }

    public virtual ICollection<Partenariat> Partenariats { get; set; } = new List<Partenariat>();
}
