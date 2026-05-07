using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class ArgelProduitsAuto
{
    public string? Categorie { get; set; }

    public string Ref { get; set; } = null!;

    public string? Libelle { get; set; }

    public string Prix { get; set; } = null!;

    public DateTime? Debut { get; set; }

    public DateTime? Fin { get; set; }

    public int? Catalogue { get; set; }

    public int CodePeriode { get; set; }

    public int Annee { get; set; }
}
