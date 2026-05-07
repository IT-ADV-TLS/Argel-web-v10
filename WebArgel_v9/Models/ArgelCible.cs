using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class ArgelCible
{
    public string? Civilite { get; set; }

    public string? Nom { get; set; }

    public string? Prenom { get; set; }

    public string? Adresse { get; set; }

    public string? Cp { get; set; }

    public string? Ville { get; set; }

    public string? Telephone { get; set; }

    public string? DateAppel { get; set; }

    public string? Tournee { get; set; }

    public string? Secteur { get; set; }

    public string? Centre { get; set; }

    public string? CodeClientArgel { get; set; }

    public int Easycode { get; set; }
}
