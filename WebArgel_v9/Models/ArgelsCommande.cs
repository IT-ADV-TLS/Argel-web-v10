using System;
using System.Collections.Generic;

namespace WebArgel_v9.Models;

public partial class ArgelsCommande
{
    public int Easycode { get; set; }

    public string? Civilite { get; set; }

    public string? Nom { get; set; }

    public string? Prenom { get; set; }

    public string? Adresse { get; set; }

    public string? DetailAdr { get; set; }

    public string? Pcode { get; set; }

    public string? Ville { get; set; }

    public string? Telephone { get; set; }

    public string? Commentaire { get; set; }

    public DateTime? DateLivraison { get; set; }

    public string? LieuLivraison { get; set; }

    public DateTime? DateButoir { get; set; }

    public string? Centre { get; set; }

    public string? Secteur { get; set; }

    public string? LibSecteur { get; set; }

    public string? Tournee { get; set; }

    public string? LibTournee { get; set; }

    public string? Livreur { get; set; }

    public string? LibLivreur { get; set; }

    public string? CommentaireBl { get; set; }

    public string? Reglement { get; set; }

    public string? Ref { get; set; }

    public string? Libelle { get; set; }

    public decimal? PrixU { get; set; }

    public int? Quantite { get; set; }

    public decimal? MtCde { get; set; }

    public string Ta { get; set; } = null!;

    public string? Agent { get; set; }

    public DateTime? DateCde { get; set; }

    public string? Etat { get; set; }

    public string? Contraintes { get; set; }

    public int? NbCommande { get; set; }

    public string? CodePeriode { get; set; }

    public int? Annee { get; set; }

    public string? CodeCliargel { get; set; }

    public string? Fichier { get; set; }

    public string? Cp { get; set; }

    public string? DebutLiv { get; set; }

    public string? FinLiv { get; set; }
}
