using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class tarif_festival
{
    public int id_tarif { get; set; }

    public string libelle_tarif { get; set; } = null!;

    public decimal prix_tarif { get; set; }
}
