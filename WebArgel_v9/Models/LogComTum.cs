using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class LogComTum
{
    public DateTime Jour { get; set; }

    public string Ta { get; set; } = null!;

    public string Team { get; set; } = null!;

    public decimal? LogTime { get; set; }

    public int? NbAppels { get; set; }

    public decimal? TpCom { get; set; }

    public int? NbQualif { get; set; }

    public decimal? TpComUp { get; set; }

    public decimal? ReadyTime { get; set; }

    public int? NbArg { get; set; }

    public decimal? TpComArg { get; set; }

    public decimal? OpenTime { get; set; }

    public decimal? TpComArgsup { get; set; }

    public decimal? NotreadyTimeW { get; set; }

    public decimal? NotreadyTimeNotW { get; set; }
}
