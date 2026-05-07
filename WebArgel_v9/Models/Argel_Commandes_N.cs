using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class Argel_Commandes_N
{
    public int? Easycode { get; set; }

    public string Ref { get; set; } = null!;

    public decimal? PrixU { get; set; }

    public int? Quantite { get; set; }

    public DateTime DateCde { get; set; }

    public DateTime? DateLivraison { get; set; }

    public string? Secteur { get; set; }

    public string? Tournee { get; set; }

    public string? Liveur { get; set; }

    public string ContactID { get; set; } = null!;
}
