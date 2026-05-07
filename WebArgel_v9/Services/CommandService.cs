using System.Data;
using System.Reflection;
using System.Transactions;
using DocumentFormat.OpenXml.Office.Word;
using Microsoft.EntityFrameworkCore;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;

namespace WebArgel_v9.Services
{
    public class CommandService : ICommandService
    {
        private readonly AppDbContext _context;
        public CommandService(AppDbContext context)
        {
            _context = context;
        }       
        public async Task<bool> FindByCompositeKey(int easycode, string refID)
        {
            return await _context.Argel_Commandes.AnyAsync(a => a.Easycode == easycode && a.Ref == refID);
        }

        public async Task<bool> FindByEasyCode(int easycode, DateTime dateButoir)
        {
            return await _context.Argels.AnyAsync(e => e.easycode == easycode && e.Date_appel.Date == dateButoir.Date);
        }

        public async Task<bool> InsertCommandeAsync(Argel argel , Argel_Commande commande)
        {
            argel.easycode = (int)commande.Easycode;
            if (argel.Date_appel == default) argel.Date_appel = DateTime.Now;
            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            try
            {
                if (!await FindByEasyCode((int)commande.Easycode, argel.Date_appel.Date))
                {
                    _context.Argels.Add(argel);
                }
                if (!await FindByCompositeKey((int)commande.Easycode, commande.Ref))
                {
                    _context.Argel_Commandes.Add(commande);
                }
                await _context.SaveChangesAsync();
                scope.Complete();
                return true;
            }
            catch
            {
                return false;
            }            
        }
    }
}
