using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class Argels_Commande
{
    public int easycode { get; set; }

    public string? Civilite { get; set; }

    public string? Nom { get; set; }

    public string? Prenom { get; set; }

    public string? Adresse { get; set; }

    public string? Detail_Adr { get; set; }

    public string? PCode { get; set; }

    public string? Ville { get; set; }

    public string? Telephone { get; set; }

    public string? Commentaire { get; set; }

    public DateTime? DateLivraison { get; set; }

    public string? Lieu_Livraison { get; set; }

    public DateTime? date_butoir { get; set; }

    public string? Centre { get; set; }

    public string? Secteur { get; set; }

    public string? Lib_secteur { get; set; }

    public string? Tournee { get; set; }

    public string? Lib_tournee { get; set; }

    public string? Livreur { get; set; }

    public string? Lib_Livreur { get; set; }

    public string? Commentaire_BL { get; set; }

    public string? Reglement { get; set; }

    public string? Ref { get; set; }

    public string? Libelle { get; set; }

    public decimal? PrixU { get; set; }

    public int? Quantite { get; set; }

    public decimal? MT_Cde { get; set; }

    public string TA { get; set; } = null!;

    public string? Agent { get; set; }

    public DateTime? DateCde { get; set; }

    public string? Etat { get; set; }

    public string? Contraintes { get; set; }

    public int? nb_commande { get; set; }

    public int? Code_Periode { get; set; }

    public int? Annee { get; set; }

    public string? code_cliargel { get; set; }

    public string? Fichier { get; set; }

    public string? CP { get; set; }

    public string? Debut_Liv { get; set; }

    public string? Fin_Liv { get; set; }
}
