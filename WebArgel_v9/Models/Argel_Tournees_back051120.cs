using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class Argel_Tournees_back051120
{
    public DateTime DateLivraison { get; set; }

    public string Secteur { get; set; } = null!;

    public string? Lib_secteur { get; set; }

    public string Tournee { get; set; } = null!;

    public string? Lib_tournee { get; set; }

    public string? LieuxProspection { get; set; }

    public string? Contraintes { get; set; }

    public string Centre { get; set; } = null!;

    public string Livreur { get; set; } = null!;

    public string? Lib_Livreur { get; set; }

    public string? Lieu_Livraison { get; set; }

    public DateTime DateButoir { get; set; }

    public int? nb_commande { get; set; }
}
