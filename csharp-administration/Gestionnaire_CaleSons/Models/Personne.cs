using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Personne
{
    public int Id_Personne { get; set; }

    public string? nom { get; set; }

    public string? prenom { get; set; }

    public string? email { get; set; }

    public string? telephone { get; set; }

    public virtual Animateur? Animateur { get; set; }

    public virtual Artiste? Artiste { get; set; }

    public virtual Intervenant? Intervenant { get; set; }
}
