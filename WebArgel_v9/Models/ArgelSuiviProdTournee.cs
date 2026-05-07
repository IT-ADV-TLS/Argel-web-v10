using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class ArgelSuiviProdTournee
{
    public DateTime DateButoir { get; set; }

    public string Centre { get; set; } = null!;

    public string Tournee { get; set; } = null!;

    public string Secteur { get; set; } = null!;

    public DateTime DateLivraison { get; set; }

    public string? LieuLivraison { get; set; }

    public string Livreur { get; set; } = null!;

    public string? Contraintes { get; set; }

    public int? Tot { get; set; }

    public int? TotReliquat { get; set; }

    public int? TotHc { get; set; }

    public int? CdeDemandées { get; set; }

    public int? CdeRéalisées { get; set; }

    public int? CdeRestantes { get; set; }

    public string? X { get; set; }
}
