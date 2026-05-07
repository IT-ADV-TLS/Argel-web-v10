using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class confirmation_dmt_dmc_
{
    public string? Campagne { get; set; }

    public int? Confirmation { get; set; }

    public TimeOnly? DMC { get; set; }

    public TimeOnly? DMT { get; set; }
}
