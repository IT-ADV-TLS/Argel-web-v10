using WebArgel_v9.Models;

namespace WebArgel_v9.Interfaces
{
    public interface IProductService
    {
        Task<Argel_Produit> GetByIdAsync(string refid, string cdp, int annee);
        Task<List<Argel_Produit>> getAll();
        Task<List<Argel_Produit>> GetByRef(string refId);
        Task<List<Argel_Produit>> GetByCategorie(string categorie);
        Task<List<Argel_Produit>> GetByCodePeriode(string cdp);
        Task<List<Argel_Produit>> FilterTable(string refId, string cdp);
        Task<bool> AddProduct(Argel_Produit argelProduit);
        Task EditProduct(Argel_Produit argelProduit);
        Task<(bool Success, object? Data)> DeleteProduct(Argel_Produit argelProduit, string refid, string cdp, int annee);
    }
}
