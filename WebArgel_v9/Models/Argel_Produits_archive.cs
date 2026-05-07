using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class Argel_Produits_archive
{
    public string? categorie { get; set; }

    public string Ref { get; set; } = null!;

    public string? Libelle { get; set; }

    public decimal? Prix { get; set; }

    public DateTime? Debut { get; set; }

    public DateTime? Fin { get; set; }

    public int? catalogue { get; set; }

    public int Code_Periode { get; set; }

    public int Annee { get; set; }
}
