using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class ArgelTournees3
{
    public DateTime? DateLivraison { get; set; }

    public string Secteur { get; set; } = null!;

    public string Tournee { get; set; } = null!;

    public string? Contraintes { get; set; }

    public string Livreur { get; set; } = null!;

    public string? Plateforme { get; set; }
}
