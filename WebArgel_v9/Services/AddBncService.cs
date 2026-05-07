using System.Transactions;
using Microsoft.EntityFrameworkCore;
using WebArgel_v9.Constants;
using WebArgel_v9.Helpers;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;

namespace WebArgel_v9.Services
{
    public class AddBncService : IAddBncService
    {
        private readonly DatabaseService _db;
        private readonly AppDbContext _context;
        public AddBncService(DatabaseService databaseService, AppDbContext context)
        {
            _db = databaseService;
            _context = context;
        }
        public List<Dictionary<string, string>> addTransactionsCde(ArgelCommande commande, double mtCde)
        {
            using (var scope = new TransactionScope(TransactionScopeOption.Required, TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    var result1 = AddBonCommande(commande);
                    var result2 = EditMontantcde(mtCde);
                    var combined = result1.Concat(result2).ToList();

                    scope.Complete();
                    return combined;
                }
                catch (Exception ex)
                {
                    throw new Exception("transaction failed", ex);
                }
            }
        }
        public List<Dictionary<string, string>> AddBonCommande(ArgelCommande argelCommande)
        {
            var parameters = new Dictionary<string, object>()
            {
                    {"@ContactId" , argelCommande.ContactId },
                    {"@Easycode" , argelCommande.Easycode },
                    {"@Ref" , argelCommande.Ref },
                    {"@PrixU" , argelCommande.PrixU },
                    {"@DateLivraison" , argelCommande.DateLivraison},
                    {"@Secteur" , argelCommande.Secteur },
                    {"@Tournee" , argelCommande.Tournee },
                    {"@Livreur" , argelCommande.Liveur },
                    {"@quantite" , argelCommande.Quantite },
                    {"@datecde" , argelCommande.DateCde },

                };

            var res = _db.ExecuteQuery(SqlQueries.InsertArgelCommandeQuery, parameters);
            return null;
        }
        public List<Dictionary<string, string>> EditMontantcde(double mtCde)
        {
            throw new NotImplementedException();
        }

        public async Task<Argel_Produit> FilterByRefAsync(string refKey, string dateLivraison)
        {
            int year = DateTime.Parse(dateLivraison).Year;
            string month = DateTime.Parse(dateLivraison).ToString("MM");
            return await _context.Argel_Produits
                .Join(_context.Argel_Periodes,
                    p => p.Code_Periode,
                    per => per.Code_periode,
                    (p, per) => new { p, per })
                .Where(x => x.p.Ref == refKey
                && x.p.Annee == year
                    && x.per.Debut <= DateTime.Parse(dateLivraison)
                    && x.per.Fin >= DateTime.Parse(dateLivraison))
                .Select(x => x.p)
                .FirstOrDefaultAsync();
            //return await _context.Argel_Produits.Where(p => p.Ref == refKey && _context.Argel_Periodes.Any(per => per.Annee == year && per.Code_periode.Contains(month) && per.Debut <= DateTime.Parse(dateLivraison) && per.Fin >= DateTime.Parse(dateLivraison))).FirstOrDefaultAsync();
        }

        public  Task updateMtcde(int easycode)
        {
            string accessQueryCommande = "update argel set Mt_cde=(select sum (prixu*quantite) from argel_commandes where easycode=@easycode) where easycode= @easycode";
            var param = new Dictionary<string, object>()
                {
                  {"@easycode" , easycode}
                };
            var resCmd =  _db.ExecuteQuery(accessQueryCommande, param);
            return Task.CompletedTask;
        }
    }
}
