using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class ArgelRupture
{
    public string Ref { get; set; } = null!;

    public string? TypeRupture { get; set; }

    public DateTime DebutRup { get; set; }

    public DateTime? DateReprise { get; set; }

    public string? Explication { get; set; }

    public string Centre { get; set; } = null!;

    public string? Active { get; set; }
}
