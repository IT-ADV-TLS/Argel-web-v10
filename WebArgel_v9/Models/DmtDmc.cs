using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class DmtDmc
{
    public string? Campaign { get; set; }

    public string? Contact { get; set; }

    public string? Uid { get; set; }

    public string? IdSog { get; set; }

    public string? Phone { get; set; }

    public DateTime? StartSessionScript { get; set; }

    public DateTime? EndSessionScript { get; set; }

    public DateTime? Dmc { get; set; }

    public DateTime? Dmt { get; set; }

    public int? DmcS { get; set; }

    public int? DmtS { get; set; }

    public string? Qualif { get; set; }

    public string? Type { get; set; }

    public string? Agent { get; set; }
}
