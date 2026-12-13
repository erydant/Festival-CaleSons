using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class Role
{
    public int idRole { get; set; }

    public string libelleRole { get; set; } = null!;

    public virtual ICollection<Staff> Staff { get; set; } = new List<Staff>();
}
