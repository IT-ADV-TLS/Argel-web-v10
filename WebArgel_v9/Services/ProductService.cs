using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;

namespace WebArgel_v9.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _datasContext;
        public ProductService(AppDbContext datasContext)
        {
            _datasContext = datasContext;
        }
        public async Task<bool> AddProduct(Argel_Produit argelProduit)
        {
            argelProduit.categorie = "Web"; // static as web 
            string RefID = argelProduit.Ref.Trim();
            string codePeriode = argelProduit.Code_Periode.Trim();
            int annnee = argelProduit.Annee;
            bool foreignKey = await _datasContext.Argel_Produits.AnyAsync(p => p.Ref == RefID && p.Code_Periode == argelProduit.Code_Periode && p.Annee == annnee);
            if (foreignKey)
            {
                return false;
            }
            else
            {
                try
                {
                    _datasContext.Argel_Produits.Add(argelProduit);
                    await _datasContext.SaveChangesAsync();
                }
                catch (DbUpdateException ex)
                {
                    Console.WriteLine(ex.InnerException?.Message);
                }
                return true;
            }               
        }

        public async Task<(bool Success, object? Data)> DeleteProduct(Argel_Produit argelProduit, string refid, string cdp, int annee)
        {
            var entity = await _datasContext.Argel_Produits.FirstOrDefaultAsync(a => a.Ref == refid && a.Code_Periode == cdp && a.Annee == annee);
            if (entity == null)
            {
                return (false, null);
            }

            _datasContext.Argel_Produits.Remove(entity);
            await _datasContext.SaveChangesAsync();
            return (true, await _datasContext.Argel_Produits.FirstOrDefaultAsync(a => a.Ref == refid && a.Code_Periode == cdp && a.Annee == annee));
        }

        public async Task EditProduct(Argel_Produit argelProduit)
        {
            string refId = argelProduit.Ref;
            string cdp = argelProduit.Code_Periode;
            int annee = argelProduit.Annee;
            var exist = await _datasContext.Argel_Produits.FirstOrDefaultAsync(p => p.Ref == refId && p.Code_Periode == cdp && p.Annee.Equals(annee));
            if (exist == null)
                throw new Exception("Produit introuvable !");
            var properties = typeof(ArgelProduit).GetProperties();
            foreach (var property in properties)
            {
                var currentValue = property.GetValue(exist);
                var newValue = property.GetValue(argelProduit);
                if (newValue != null && !Equals(newValue, currentValue))
                {
                    property.SetValue(exist, newValue);
                }
            }
            await _datasContext.SaveChangesAsync();
        }

        public async Task<Argel_Produit> GetByIdAsync(string refId, string cdp, int annee)
        {
            return await _datasContext.Argel_Produits.FirstOrDefaultAsync(p => p.Ref == refId && p.Code_Periode == cdp && p.Annee == annee);
        }
        public async Task<List<Argel_Produit>> getAll()
        {
            return await _datasContext.Argel_Produits.ToListAsync();
        }
        public async Task<List<Argel_Produit>> GetByRef(string refId)
        {
            return await _datasContext.Argel_Produits.Where(r => r.Ref == refId).ToListAsync();
        }

        public async Task<List<Argel_Produit>> GetByCategorie(string categorie)
        {
            return await _datasContext.Argel_Produits.Where(r => r.categorie == categorie).ToListAsync();
        }
        public async Task<List<Argel_Produit>> GetByCodePeriode(string cdp)
        {
            return await _datasContext.Argel_Produits.Where(r => r.Code_Periode == cdp).ToListAsync();
        }

        public async Task<List<Argel_Produit>> FilterTable(string refId, string cdp)
        {
            if (string.IsNullOrEmpty(cdp))
            {
                return await GetByRef(refId);
            }
            else if (string.IsNullOrEmpty(refId))
            {
                return await GetByCodePeriode(cdp);
            }
            return await _datasContext.Argel_Produits.Where(f => f.Code_Periode.ToLower() == cdp && f.Ref.ToLower() == refId).ToListAsync();
        }
    }
}
