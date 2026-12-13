using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Commande
{
    public int Id_Commande { get; set; }

    public DateTime? date_achat { get; set; }

    public decimal montant_total { get; set; }

    public int Id_Utilisateur { get; set; }

    public virtual Utilisateur Id_UtilisateurNavigation { get; set; } = null!;

    public virtual ICollection<Reservation> Id_Reservations { get; set; } = new List<Reservation>();

    public virtual ICollection<Utilisateur> Id_Utilisateurs { get; set; } = new List<Utilisateur>();
}
