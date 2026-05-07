using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class ARGEL_Cible
{
    public string? civilite { get; set; }

    public string? nom { get; set; }

    public string? Prenom { get; set; }

    public string? Adresse { get; set; }

    public string? cp { get; set; }

    public string? Ville { get; set; }

    public string? TELEPHONE { get; set; }

    public string? date_appel { get; set; }

    public string? tournee { get; set; }

    public string? secteur { get; set; }

    public string? centre { get; set; }

    public string? CODE_CLIENT_ARGEL { get; set; }

    public int easycode { get; set; }
}
