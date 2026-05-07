using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class BcListeProduit
{
    public string Easycode { get; set; } = null!;

    public string Ref { get; set; } = null!;

    public string? Libelle { get; set; }

    public decimal? PrixU { get; set; }

    public int? Quantite { get; set; }

    public string? DateCommande { get; set; }

    public string? DateLivraison { get; set; }
}
