using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class SOGETREL_N
{
    public string ID_SOG { get; set; } = null!;

    public string? ID_CONTACT_NIXXIS { get; set; }

    public string ID_APPEL_NIXXIS { get; set; } = null!;

    public string? Type_Appel { get; set; }

    public DateTime? DateHeureAppel { get; set; }

    public int? TP_COM { get; set; }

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
