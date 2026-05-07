using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class BC_liste_produit
{
    public string Easycode { get; set; } = null!;

    public string Ref { get; set; } = null!;

    public string? Libelle { get; set; }

    public decimal? PrixU { get; set; }

    public int? Quantite { get; set; }

    public string? Date_Commande { get; set; }

    public string? Date_Livraison { get; set; }
}
