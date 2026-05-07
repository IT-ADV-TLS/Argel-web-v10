using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class Argel_Rupture
{
    public string Ref { get; set; } = null!;

    public string? Type_Rupture { get; set; }

    public DateTime Debut_Rup { get; set; }

    public DateTime? Date_Reprise { get; set; }

    public string? Explication { get; set; }

    public string Centre { get; set; } = null!;

    public string? Active { get; set; }
}
