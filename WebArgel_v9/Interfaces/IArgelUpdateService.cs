using WebArgel_v9.Models;

namespace WebArgel_v9.Interfaces
{
    public interface IArgelUpdateService
    {
        Task<(bool Success, object? Data)> UpdateArgelAndCommandeAsync(Argel argel, Argel_Commande commande);
    }
}
