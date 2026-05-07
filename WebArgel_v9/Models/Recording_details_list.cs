using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class Recording_details_list
{
    public int? easycode { get; set; }

    public string? usr_name { get; set; }

    public long? code { get; set; }

    public DateOnly? datex { get; set; }

    public DateTime start_time { get; set; }

    public int duration { get; set; }

    public short origin { get; set; }

    public string? from_address { get; set; }

    public string? to_address { get; set; }

    public string? shortname { get; set; }

    public string? id_sog { get; set; }

    public DateTime? date_intervention { get; set; }

    public string? fyt { get; set; }

    public DateTime? date_decalage { get; set; }

    public string? mobile_phone_value { get; set; }

    public string? recording_key { get; set; }

    public string? time_stamp { get; set; }

    public string? file_size { get; set; }

    public string? rec_time { get; set; }

    public string? rep { get; set; }

    public string statut_metier { get; set; } = null!;
}
