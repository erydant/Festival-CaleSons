using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Artiste
{
    public int Id_Personne { get; set; }

    public string? domaine { get; set; }

    public string? url_facebook { get; set; }

    public string? url_site_web { get; set; }

    public virtual Personne Id_PersonneNavigation { get; set; } = null!;

    public virtual ICollection<Exposition> Id_Manifestations { get; set; } = new List<Exposition>();

    public virtual ICollection<Concert> Id_ManifestationsNavigation { get; set; } = new List<Concert>();
}
