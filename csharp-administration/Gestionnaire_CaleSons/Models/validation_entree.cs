using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class validation_entree
{
    public int Id_Reservation { get; set; }

    public DateTime? heure_validation { get; set; }

    public int Id_Staff { get; set; }

    public virtual Reservation Id_ReservationNavigation { get; set; } = null!;

    public virtual Staff Id_StaffNavigation { get; set; } = null!;
}
