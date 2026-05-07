using System.Data;
using Microsoft.EntityFrameworkCore;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;

namespace WebArgel_v9.Services
{
    public class EditService : IEditService
    {
        private readonly AppDbContext _context;

        public EditService(AppDbContext context)
        {
            _context = context;
        }

        public Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<(bool Success, object? Data)> DeleteCommande(int easycode, string cmdRef)
        {
            var entity = await _context.Argel_Commandes.FirstOrDefaultAsync(a => a.Easycode == easycode && a.Ref == cmdRef);
            if (entity == null)
            {
                return (false, null);
            }

            _context.Argel_Commandes.Remove(entity);
            await _context.SaveChangesAsync();
            return (true, await _context.Argel_Commandes.FirstOrDefaultAsync(a => a.Easycode == easycode && a.Ref == cmdRef));
        }

        public async Task<List<Argel_Commande>> getAllCommandeByEasyCode(int easycode)
        {
            var commandes =  await _context.Argel_Commandes
                                 .Where(c => c.Easycode == easycode)
                                 .ToListAsync();
            return Mapper.TrimFields(commandes);
        }

        public async Task<Argel> GetByIdAsync(int id)
        {
            return await _context.Argels.FirstOrDefaultAsync(e => e.easycode == id);
        }

        public async Task<Argel_Commande> GetByIdCommande(int id)
        {
            return await _context.Argel_Commandes.FirstOrDefaultAsync(e => e.Easycode == id);
        }

        public async Task UpdateAsync(Argel entity)
        {
            _context.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<Dictionary<string, string>> GetProductName(dynamic argelCommandes)
        {
            var results = new Dictionary<string, string>();
            foreach (var argelCommande in argelCommandes)
            {
                string refID = argelCommande.Ref.ToString().Trim();
                DateTime dateLiv = argelCommande.DateLivraison.Date;
                int year = dateLiv.Year;
                var Libelle =
                await (from p in _context.Argel_Produits
                       where p.Ref == refID
                             && (from per in _context.Argel_Periodes
                                 where per.Debut <= dateLiv
                                    && per.Fin >= dateLiv
                                    && per.Annee == year
                                 select per.Code_periode)
                                .Contains(p.Code_Periode)
                       select p.Libelle).FirstOrDefaultAsync();
                results[refID] = Libelle;
            }
            return results;
        }
        public async Task UpdateCommandeAsync(Argel_Commande commande)
        {
            //var exist = await _context.Argel_Commandes.FindAsync(commande.Easycode, commande.Ref);
            var exists = await _context.Argel_Commandes
                .Where(c => c.Easycode == commande.Easycode)
                .ToListAsync();

            if (exists == null || exists.Count == 0) return;

            foreach (var exist in exists)
            {
                var entry = _context.Entry(exist);
                var keyNames = entry.Metadata.FindPrimaryKey()?
                    .Properties.Select(p => p.Name)
                    .ToHashSet();

                foreach (var prop in typeof(Argel_Commande).GetProperties())
                {
                    if (keyNames.Contains(prop.Name)) continue;

                    var value = prop.GetValue(commande);
                    if (value is DateTime dt && dt < new DateTime(1753, 1, 1)) continue;

                    if (value != null && prop.CanWrite && !prop.GetMethod.IsVirtual)
                    {
                        prop.SetValue(exist, value);
                        entry.Property(prop.Name).IsModified = true;
                    }
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task SyncSecteurTourneeAsync(Argel argel, Argel_Commande argelCommande)
        {
            var oldArgel = await _context.Argels
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.easycode == argel.easycode);

            if (oldArgel != null &&
               (oldArgel.Secteur != argel.Secteur || oldArgel.Tournee != argel.Tournee))
            {
                argelCommande.Secteur = argel.Secteur;
                argelCommande.Tournee = argel.Tournee;
            }
        }
    }
}
