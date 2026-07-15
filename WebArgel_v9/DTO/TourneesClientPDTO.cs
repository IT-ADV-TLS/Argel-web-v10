using WebArgel_v9.Helpers;

namespace WebArgel_v9.DTO
{
    public class TourneesClientPDTO
    {
        /*public string? Centre { get; set; }
        public string? LieuxAProspecter { get; set; }
        public string? IrisOuRues { get; set; }
        public string? CP { get; set; }
        public string? TypePotentiel { get; set; }
        public string? Secteur { get; set; }
        public string? NumTournc { get; set; }
        public string? Livreur { get; set; }
        public string? LieuDeLivraison { get; set; }
        public DateTime? DateButoir { get; set; }
        public bool? Soir { get; set; }
        public string? Contraintes { get; set; }
        public DateTime? DateLivraison { get; set; }
        public DateTime? DateDerniereProspection { get; set; }
        public string? Catalogue { get; set; }
        public int? NbDansMois { get; set; }
        public string? CentreAppel { get; set; }
        public int? ClientsCommandes { get; set; }
        public int? ClientRealises { get; set; }
        public int? NbFichesAuDepart { get; set; }
        public int? NbFichesExploitees { get; set; }
        public decimal? CaHtCentreAppel { get; set; }
        public decimal? CaHtRealise { get; set; }
        public DateTime? ProchaineLivrLe { get; set; }*/
        [ExcelColumn("Centre")]
        public string? Centre { get; set; }

        [ExcelColumn("Lieux à Prospecter")]
        public string? LieuxAProspecter { get; set; }

        [ExcelColumn("Iris_ou_Rues")]
        public string? IrisOuRues { get; set; }

        [ExcelColumn("C.P.")]
        public string? CP { get; set; }

        [ExcelColumn("Type Potentiel")]
        public string? TypePotentiel { get; set; }

        [ExcelColumn("Secteur")]
        public string? Secteur { get; set; }

        [ExcelColumn("NumTournc")]
        public string? NumTournc { get; set; }

        [ExcelColumn("Livreur")]
        public string? Livreur { get; set; }

        [ExcelColumn("Lieu de livraison")]
        public string? LieuDeLivraison { get; set; }

        [ExcelColumn("Date Butoir")]
        public string? DateButoir { get; set; }

        [ExcelColumn("Soir")]
        public string? Soir { get; set; }

        [ExcelColumn("Contraintes")]
        public string? Contraintes { get; set; }

        [ExcelColumn("Date Livraison")]
        public string? DateLivraison { get; set; }

        [ExcelColumn("Date Dernière Prospection")]
        public string? DateDerniereProspection { get; set; }

        [ExcelColumn("Catalogue")]
        public string? Catalogue { get; set; }

        [ExcelColumn("Nb Dans Mois")]
        public string? NbDansMois { get; set; }

        [ExcelColumn("Centre Appel")]
        public string? CentreAppel { get; set; }

        [ExcelColumn("Clients Commandés")]
        public string? ClientsCommandes { get; set; }

        [ExcelColumn("Client réalisés")]
        public string? ClientRealises { get; set; }

        [ExcelColumn("Nb Fiches au départ")]
        public string? NbFichesAuDepart { get; set; }

        [ExcelColumn("Nb Fiches exploitées")]
        public string? NbFichesExploitees { get; set; }

        [ExcelColumn("Ca. HT Centre d'Appel")]
        public string? CaHtCentreAppel { get; set; }

        [ExcelColumn("CA HT Réalisé")]
        public string? CaHtRealise { get; set; }

        [ExcelColumn("Prochaine Livr le")]
        public string? ProchaineLivrLe { get; set; }
    }
}
