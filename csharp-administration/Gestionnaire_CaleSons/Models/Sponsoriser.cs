using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Sponsoriser
{
    public int Id_Festival { get; set; }

    public int Id_Sponsor { get; set; }

    public string code_sponsor { get; set; } = null!;

    public DateTime? date_utilisation { get; set; }

    public virtual Festival Id_FestivalNavigation { get; set; } = null!;

    public virtual Sponsor Id_SponsorNavigation { get; set; } = null!;
}
