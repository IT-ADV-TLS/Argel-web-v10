using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class HistoriquePausesAgent
{
    public string Cp { get; set; } = null!;

    public string Agent { get; set; } = null!;

    public string? Motif { get; set; }

    public DateTime Debut { get; set; }

    public DateTime? Fin { get; set; }
}
