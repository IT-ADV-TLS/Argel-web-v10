using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class ArgelTournee
{
    public DateTime DateLivraison { get; set; }

    public string Secteur { get; set; } = null!;

    public string? LibSecteur { get; set; }

    public string Tournee { get; set; } = null!;

    public string? LibTournee { get; set; }

    public string? LieuxProspection { get; set; }

    public string? Contraintes { get; set; }

    public string Centre { get; set; } = null!;

    public string Livreur { get; set; } = null!;

    public string? LibLivreur { get; set; }

    public string? LieuLivraison { get; set; }

    public DateTime DateButoir { get; set; }

    public int? NbCommande { get; set; }

    public string? X { get; set; }

    public DateTime? ProchaineLivr { get; set; }
}
