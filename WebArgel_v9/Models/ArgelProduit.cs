using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class ArgelProduit
{
    public string? Categorie { get; set; }

    public string Ref { get; set; } = null!;

    public string? Libelle { get; set; }

    public decimal? Prix { get; set; }

    public DateTime? Debut { get; set; }

    public DateTime? Fin { get; set; }

    public int? Catalogue { get; set; }

    public string CodePeriode { get; set; } = null!;

    public int Annee { get; set; }
}
