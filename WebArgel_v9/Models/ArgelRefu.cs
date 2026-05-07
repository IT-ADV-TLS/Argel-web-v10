using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class ArgelRefu
{
    public double? NClient { get; set; }

    public string? NomClient { get; set; }

    public string? NTéléphoneClient { get; set; }

    public string? MotifDuRefus { get; set; }

    public double? Code { get; set; }

    public DateTime? DateLivraisonInitiale { get; set; }

    public DateTime? DateRefus { get; set; }

    public string? Agent { get; set; }
}
