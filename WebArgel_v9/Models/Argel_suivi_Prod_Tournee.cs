using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class Argel_suivi_Prod_Tournee
{
    public DateTime DateButoir { get; set; }

    public string Centre { get; set; } = null!;

    public string Tournee { get; set; } = null!;

    public string Secteur { get; set; } = null!;

    public DateTime DateLivraison { get; set; }

    public string? Lieu_Livraison { get; set; }

    public string Livreur { get; set; } = null!;

    public string? Contraintes { get; set; }

    public int? tot { get; set; }

    public int? tot_reliquat { get; set; }

    public int? tot_HC { get; set; }

    public int? Cde_demandées { get; set; }

    public int? Cde_réalisées { get; set; }

    public int? Cde_Restantes { get; set; }

    public string? x { get; set; }
}
