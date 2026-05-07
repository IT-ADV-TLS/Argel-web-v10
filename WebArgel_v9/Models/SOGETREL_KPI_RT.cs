using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class SOGETREL_KPI_RT
{
    public int? Appels_Att { get; set; }

    public int? appels_composés { get; set; }

    public int? appels_presentes { get; set; }

    public int? appels_presentes_handled { get; set; }

    public int? appels_dur1 { get; set; }

    public int? appels_dur2 { get; set; }

    public int? appels_dur3 { get; set; }

    public float? DMT { get; set; }

    public int? nb_ag_avail { get; set; }

    public int? appels_OUT_handled { get; set; }

    public string? cp { get; set; }

    public int? appels_presentes_scripts { get; set; }
}
