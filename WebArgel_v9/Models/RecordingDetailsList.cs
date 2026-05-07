using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class RecordingDetailsList
{
    public int? Easycode { get; set; }

    public string? UsrName { get; set; }

    public long? Code { get; set; }

    public DateOnly? Datex { get; set; }

    public DateTime StartTime { get; set; }

    public int Duration { get; set; }

    public short Origin { get; set; }

    public string? FromAddress { get; set; }

    public string? ToAddress { get; set; }

    public string? Shortname { get; set; }

    public string? IdSog { get; set; }

    public DateTime? DateIntervention { get; set; }

    public string? Fyt { get; set; }

    public DateTime? DateDecalage { get; set; }

    public string? MobilePhoneValue { get; set; }

    public string? RecordingKey { get; set; }

    public string? TimeStamp { get; set; }

    public string? FileSize { get; set; }

    public string? RecTime { get; set; }

    public string? Rep { get; set; }

    public string StatutMetier { get; set; } = null!;
}
