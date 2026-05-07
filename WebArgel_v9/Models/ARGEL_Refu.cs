using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class ARGEL_Refu
{
    public double? N__Client { get; set; }

    public string? Nom_Client { get; set; }

    public string? N_TéléphoneClient { get; set; }

    public string? Motif_du_refus { get; set; }

    public double? Code { get; set; }

    public DateTime? Date_Livraison_Initiale { get; set; }

    public DateTime? Date_refus { get; set; }

    public string? agent_ { get; set; }
}
