using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Avi
{
    public int Id_Avis { get; set; }

    public decimal? note { get; set; }

    public string? comm { get; set; }

    public DateTime? date_creation { get; set; }

    public int? statut_moderation { get; set; }

    public DateTime? date_moderation { get; set; }

    public string? motif_refus { get; set; }

    public int? Id_Manifestation { get; set; }

    public int? Id_Festival { get; set; }

    public int Id_Utilisateur { get; set; }

    public virtual Festival? Id_FestivalNavigation { get; set; }

    public virtual Manifestation? Id_ManifestationNavigation { get; set; }

    public virtual Utilisateur Id_UtilisateurNavigation { get; set; } = null!;

    public virtual Statut? statut_moderationNavigation { get; set; }
}
