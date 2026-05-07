using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class ConfirmationDmtDmc
{
    public string? Campagne { get; set; }

    public int? Confirmation { get; set; }

    public TimeOnly? Dmc { get; set; }

    public TimeOnly? Dmt { get; set; }
}
