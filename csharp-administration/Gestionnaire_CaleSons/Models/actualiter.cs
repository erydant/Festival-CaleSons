using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class actualiter
{
    public int id_actu { get; set; }

    public string titre { get; set; } = null!;

    public string message { get; set; } = null!;

    public DateTime created_at { get; set; }

    public int id_staff { get; set; }

    public virtual Staff id_staffNavigation { get; set; } = null!;
}
