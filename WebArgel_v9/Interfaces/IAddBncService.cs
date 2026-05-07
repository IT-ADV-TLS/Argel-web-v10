using WebArgel_v9.Models;

namespace WebArgel_v9.Interfaces
{
    public interface IAddBncService
    {
        public List<Dictionary<string, string>> addTransactionsCde(ArgelCommande commande, double mtCde);
        public List<Dictionary<string, string>> AddBonCommande(ArgelCommande argelCommande);
        public List<Dictionary<string, string>> EditMontantcde(double mtCde);
        Task<Argel_Produit> FilterByRefAsync(string refKey, string datelivraison);
        public  Task updateMtcde(int easycode);
    }
}
