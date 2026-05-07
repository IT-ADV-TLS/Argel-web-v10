using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class Log_Com_Tum
{
    public DateTime Jour { get; set; }

    public string TA { get; set; } = null!;

    public string Team { get; set; } = null!;

    public decimal? Log_time { get; set; }

    public int? nb_appels { get; set; }

    public decimal? Tp_com { get; set; }

    public int? nb_qualif { get; set; }

    public decimal? Tp_com_up { get; set; }

    public decimal? ready_time { get; set; }

    public int? nb_arg { get; set; }

    public decimal? tp_com_arg { get; set; }

    public decimal? Open_time { get; set; }

    public decimal? tp_com_argsup { get; set; }

    public decimal? notready_time_W { get; set; }

    public decimal? notready_time_notW { get; set; }
}
