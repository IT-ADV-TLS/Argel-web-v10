using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class historique_pauses_agent
{
    public string cp { get; set; } = null!;

    public string agent { get; set; } = null!;

    public string? motif { get; set; }

    public DateTime debut { get; set; }

    public DateTime? fin { get; set; }
}
