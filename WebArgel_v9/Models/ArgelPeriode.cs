using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class ArgelPeriode
{
    public int? Annee { get; set; }

    public string? CodePeriode { get; set; }

    public DateTime? Debut { get; set; }

    public DateTime? Fin { get; set; }
}
