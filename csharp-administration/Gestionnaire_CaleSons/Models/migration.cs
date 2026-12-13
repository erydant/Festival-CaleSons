using System;
using System.Collections.Generic;

namespace Gestionnaire_CaleSons.Models;

public partial class migration
{
    public uint id { get; set; }

    public string migration1 { get; set; } = null!;

    public int batch { get; set; }
}
