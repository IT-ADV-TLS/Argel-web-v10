using System.Text;
using WebArgel_v9.DTO;
using WebArgel_v9.Helpers;
using WebArgel_v9.Interfaces;

namespace WebArgel_v9.Services
{
    public class ExtractClientService : IExtractClientService
    {
        public byte[] ExportCLIFile(IEnumerable<CLIRecord> data)
        {
            var stringBuilder = new StringBuilder();
            foreach (var item in data)
            {
                var line =
                    DictionaryExtensions.FixedLenght(item.NumClient, 8) +
                    DictionaryExtensions.FixedLenght(item.Civilite, 5) +
                    DictionaryExtensions.FixedLenght(item.Nom, 32) +
                    DictionaryExtensions.FixedLenght(item.Prenom, 32) +
                    DictionaryExtensions.FixedLenght(item.Adresse, 32) +
                    DictionaryExtensions.FixedLenght(item.Detail_ADR, 32) +
                    DictionaryExtensions.FixedLenght(item.CodePostal, 5) +
                    DictionaryExtensions.FixedLenght(item.Ville, 32) +
                    DictionaryExtensions.FixedLenght(item.telephone, 12) +
                    DictionaryExtensions.FixedLenght(item.Fax, 12) +
                    DictionaryExtensions.FixedLenght(item.Secteur, 4) +
                    DictionaryExtensions.FixedLenght(item.Tournee, 2) +
                    DictionaryExtensions.FixedLenght(item.Datelivraison, 8) +
                    DictionaryExtensions.FixedLenght(item.CodeArgel, 8) +
                    DictionaryExtensions.FixedLenght(item.DebutLiv, 5) +
                    DictionaryExtensions.FixedLenght(item.FinLiv, 5);
                stringBuilder.AppendLine(line);
            }
            //return Encoding.UTF8.GetBytes(stringBuilder.ToString());
            return Encoding.GetEncoding(1252).GetBytes(stringBuilder.ToString());
        }
        [Obsolete]
        public byte[] ExportDETFileCS(IEnumerable<DETRecord> data)
        {
            var stringBuilder = new StringBuilder();

            foreach (var item in data)
            {
                var line =
                    DictionaryExtensions.FixedLenght(item.Site, 3) +
                    DictionaryExtensions.FixedLenght("3025", 4) +
                    DictionaryExtensions.FixedLenght(item.NumCommande, 10) +
                    DictionaryExtensions.FixedLenght(item.NumClient, 8) +
                    DictionaryExtensions.FixedLenght(item.TA, 4) +
                    DictionaryExtensions.FixedLenght(item.Secteur, 4) +
                    DictionaryExtensions.FixedLenght(item.Livreur, 4) +
                    DictionaryExtensions.FixedLenght(item.DateButoir, 8) +
                    DictionaryExtensions.FixedLenght(item.Datelivraison, 8) +
                    DictionaryExtensions.FixedLenght(item.refP, 4) +
                    DictionaryExtensions.FixedLenght(item.Quantite?.ToString(), 3) +
                    DictionaryExtensions.FixedLenght(item.Tournee, 2) +
                    DictionaryExtensions.FixedLenght(item.LibelleTournee, 12) +
                    DictionaryExtensions.FixedLenght(item.Lieu_Liv, 6);

                stringBuilder.AppendLine(line);
            }
            return Encoding.UTF8.GetBytes(stringBuilder.ToString());
        }
        public byte[] ExportDETFile(IEnumerable<DETRecord> data, int numExtraction)
        {
            var stringBuilder = new StringBuilder();
            foreach (var item in data)
            {
                var line =
                    DictionaryExtensions.FixedLenght(item.Site, 3) +
                    DictionaryExtensions.FixedLenght(numExtraction.ToString(), 4) +
                    DictionaryExtensions.FixedLenght(item.NumCommande, 10) +
                    DictionaryExtensions.FixedLenght(item.NumClient, 8) +
                    DictionaryExtensions.FixedLenght(item.TA, 4) +
                    DictionaryExtensions.FixedLenght(item.Secteur, 4) +
                    DictionaryExtensions.FixedLenght(item.Livreur, 4) +
                    DictionaryExtensions.FixedLenght(item.DateButoir, 8) +
                    DictionaryExtensions.FixedLenght(item.Datelivraison, 8) +
                    DictionaryExtensions.FixedLenght(item.refP, 4) +
                    DictionaryExtensions.FixedLenght(item.Quantite?.ToString(), 3) +
                    DictionaryExtensions.FixedLenght(item.Tournee, 2) +
                    DictionaryExtensions.FixedLenght(item.LibelleTournee, 12) +
                    DictionaryExtensions.FixedLenght(item.Lieu_Liv, 6);

                stringBuilder.AppendLine(line);
            }            
            return Encoding.GetEncoding(1252).GetBytes(stringBuilder.ToString());
        }       
    }
}
