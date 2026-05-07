using System.Transactions;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.EntityFrameworkCore;
using WebArgel_v9.Helpers;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;

namespace WebArgel_v9.Services
{
    public class ArgelUpdateService :IArgelUpdateService
    {
        private readonly AppDbContext _context;
        private readonly IEditService _edit;
        private readonly DatabaseService _db;
        public ArgelUpdateService(IEditService edit, DatabaseService db)
        {
            _edit = edit;
            _db = db;
        }
        public async Task<(bool Success, object? Data)> UpdateArgelAndCommandeAsync(Argel argel, Argel_Commande commande)
        {
            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                await _edit.SyncSecteurTourneeAsync(argel, commande);
                await _edit.UpdateAsync(argel);
                await _edit.UpdateCommandeAsync(commande);
                var data = await _edit.GetByIdCommande(commande.Easycode ?? 0);
                string accessQueryCommande = "update argel set Mt_cde=(select sum (prixu*quantite) from argel_commandes where easycode=@easycode) where easycode= @easycode";
                var param = new Dictionary<string, object>()
                {
                  {"@easycode" , commande.Easycode}
                };
                var resCmd = _db.ExecuteQuery(accessQueryCommande, param);
                scope.Complete();
                return (true, data);
            }
            catch
            {
                return (false, new object());
            }
        }
    }
}
