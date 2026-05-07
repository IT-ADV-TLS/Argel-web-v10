using WebArgel_v9.Models;

namespace WebArgel_v9.Interfaces
{
    public interface IEditService
    {
        Task<Argel> GetByIdAsync(int id);
        Task UpdateAsync(Argel entity);

        Task DeleteAsync(int id);
        Task<Argel_Commande> GetByIdCommande(int id);
        Task<List<Argel_Commande>> getAllCommandeByEasyCode(int easycode);
        Task UpdateCommandeAsync(Argel_Commande commande);
        //Task<ArgelCommande>
        Task<(bool Success, object? Data)> DeleteCommande(int easycode, string cmdRef);

        Task<Dictionary<string, string>> GetProductName(dynamic argelCommande);
        Task SyncSecteurTourneeAsync(Argel argel, Argel_Commande argelCommande);
    }
}
