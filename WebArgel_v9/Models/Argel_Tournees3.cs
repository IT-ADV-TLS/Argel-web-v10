using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class Argel_Tournees3
{
    public DateTime? DateLivraison { get; set; }

    public string secteur { get; set; } = null!;

    public string tournee { get; set; } = null!;

    public string? contraintes { get; set; }

    public string livreur { get; set; } = null!;

    public string? plateforme { get; set; }
}
