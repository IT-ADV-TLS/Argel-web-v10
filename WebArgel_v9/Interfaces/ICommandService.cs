using WebArgel_v9.Models;

namespace WebArgel_v9.Interfaces
{
    public interface ICommandService
    {
        Task<bool> FindByEasyCode(int easycode, DateTime dateButoir);
        Task<bool> FindByCompositeKey(int easycode, string refID);
        Task<bool> InsertCommandeAsync(Argel argel, Argel_Commande commande);
    }
}
