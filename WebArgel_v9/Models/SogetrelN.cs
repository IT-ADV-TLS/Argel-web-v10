using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class SogetrelN
{
    public string IdSog { get; set; } = null!;

    public string? IdContactNixxis { get; set; }

    public string IdAppelNixxis { get; set; } = null!;

    public string? TypeAppel { get; set; }

    public DateTime? DateHeureAppel { get; set; }

    public int? TpCom { get; set; }

    public string? Agent { get; set; }

    public string? FileAttente { get; set; }

    public string? Cellule { get; set; }

    public string? Qualification { get; set; }

    public string? Motif { get; set; }

    public string? SousMotif { get; set; }

    public string? Decharge { get; set; }

    public string? Type { get; set; }

    public string? Resultat { get; set; }

    public DateTime? DateIntervention { get; set; }
}
