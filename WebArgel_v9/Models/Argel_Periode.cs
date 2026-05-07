using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class Argel_Periode
{
    public int? Annee { get; set; }

    public string? Code_periode { get; set; }

    public DateTime? Debut { get; set; }

    public DateTime? Fin { get; set; }
}
