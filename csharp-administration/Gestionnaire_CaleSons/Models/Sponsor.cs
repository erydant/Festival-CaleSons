using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Sponsor
{
    public int Id_Sponsor { get; set; }

    public string? nom_entreprise { get; set; }

    public string? secteur_act { get; set; }

    public string? contact_nom { get; set; }

    public string? contact_email { get; set; }

    public string? contact_tel { get; set; }

    public string? desc_ { get; set; }

    public string? url_logo { get; set; }

    public string? url_site { get; set; }

    public virtual ICollection<Partenariat> Partenariats { get; set; } = new List<Partenariat>();

    public virtual ICollection<Sponsoriser> Sponsorisers { get; set; } = new List<Sponsoriser>();
}
