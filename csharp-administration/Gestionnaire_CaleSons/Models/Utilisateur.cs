using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Utilisateur
{
    public int Id_Utilisateur { get; set; }

    public string? nom { get; set; }

    public string? prenom { get; set; }

    public string email { get; set; } = null!;

    public string? telephone { get; set; }

    public string mdp { get; set; } = null!;

    public string? remember_token { get; set; }

    public sbyte? isFirstConnection { get; set; }

    public virtual ICollection<Avi> Avis { get; set; } = new List<Avi>();

    public virtual ICollection<Commande> Commandes { get; set; } = new List<Commande>();

    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    public virtual ICollection<Commande> Id_Commandes { get; set; } = new List<Commande>();
}
