using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Type_Lieu
{
    public int id { get; set; }

    public string libelle { get; set; } = null!;

    public virtual ICollection<Lieu> Lieus { get; set; } = new List<Lieu>();
}
