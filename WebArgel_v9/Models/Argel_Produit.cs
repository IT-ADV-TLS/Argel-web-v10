using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class Argel_Produit
{
    public string? categorie { get; set; }

    public string Ref { get; set; } = null!;

    public string? Libelle { get; set; }

    public decimal? Prix { get; set; }

    public DateTime? Debut { get; set; }

    public DateTime? Fin { get; set; }

    public int? catalogue { get; set; }

    public string Code_Periode { get; set; } = null!;

    public int Annee { get; set; }
}
