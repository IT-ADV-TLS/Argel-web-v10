using Microsoft.AspNetCore.Mvc;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;
using WebArgel_v9.Helpers;
using WebArgel_v9.Constants;
using DocumentFormat.OpenXml.Bibliography;

namespace WebArgel_v9.Controllers
{
    public class EditParDateButoirController : Controller
    {
        private readonly IEditService _edit;
        private readonly IArgelUpdateService _argelUpdateService;
        private readonly DatabaseService _db;
        private readonly ICacheService _cache;

        public EditParDateButoirController(IEditService edit, IArgelUpdateService argelUpdateService, DatabaseService db, ICacheService cache)
        {
            _edit = edit;
            _argelUpdateService = argelUpdateService;
            _db = db;
            _cache = cache;
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _edit.GetByIdAsync(id);
            Mapper.TrimFields(new List<Argel> { entity });
            var argelcommande = await _edit.GetByIdCommande(id);
            var ac = await _edit.getAllCommandeByEasyCode(id);
            var parameters = new Dictionary<string, object>()
            {
                { "@dateButoir", entity.Date_appel},
                { "@secteur", entity.Secteur},
                { "@tournee", entity.Tournee},
            };
            if (ac == null || ac.Count == 0)
            {

                var res = _db.ExecuteQuery(SqlQueries.missedDataArgelCommande, parameters);
                //var datetest = (DateTime?)res.FirstOrDefault()?["dateLivraison"];
                //var livreurTest = res.FirstOrDefault()?["livreur"];
                //argelcommande.Liveur = livreurTest;
                //argelcommande.DateLivraison = datetest;
                var row = res.FirstOrDefault();
                if (argelcommande == null)
                    argelcommande = new Argel_Commande();
                argelcommande.Liveur = row != null && row["livreur"] != DBNull.Value ? row["livreur"]?.ToString()?.Trim() : "0000";
                argelcommande.DateLivraison = row != null && row["dateLivraison"] != null
                    ? (DateTime?)row["dateLivraison"]
                    : new DateTime();
            }
            var productName = await _edit.GetProductName(ac);
            ViewData["LibelleList"] = productName;
            if (entity == null)
                return NotFound();
            /// Filter on the products who are not available on this month 
            
            
            
            var dateLivraison = ac.FirstOrDefault()?.DateLivraison.Value;
            string monthap = dateLivraison?.Month.ToString("00");
            string annee = dateLivraison?.Year.ToString("00");
            var productsParam = new Dictionary<string, object>()
            {
                { "@Annee", annee },
                { "@codePeriode", monthap },
            };

            var availableProducts = _db.ExecuteQuery(SqlQueries.availableProducts, productsParam);
            var availableRefs = ac.Where(c => availableProducts.Any(p => p["Ref"].ToString() == c.Ref)).ToList();
            var notAvailableRefs = ac.Where(c => !availableProducts.Any(p => p["Ref"].ToString() == c.Ref)).ToList();
            ViewData["Data"] = ac;
            ViewBag.NotAvailableRefs = notAvailableRefs;
            var model = Tuple.Create(entity, argelcommande);
            return View("~/Views/Business/EditParDateButoire.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind(Prefix = "Item1")] Argel argel, [Bind(Prefix = "Item2")] Argel_Commande argelCommande)
        {
            if (!ModelState.IsValid)
                return BadRequest();
            var (success, data) = await _argelUpdateService.UpdateArgelAndCommandeAsync(argel, argelCommande);
            
            if (success)
            {
                TempData["SuccessMessageEdit"] = "✅ Mise à jour effectuée avec succès.";
                ViewData["Data"] = data;
                _cache.cleanCache();
                // redirect harm the best practice of mvc '(demanded by client !' 
                return RedirectToAction("Edit", "EditParDateButoir", new { id = id });
            }
            else
            {
                TempData["SuccessMessage"] = "Erreur de mise à jours verifier vos donnees";
                var argelcommandeFails = await _edit.GetByIdCommande(id);
                var ac =  await _edit.getAllCommandeByEasyCode(id);
                ViewData["Data"] = ac;
                Tuple<Argel, Argel_Commande> viewModel = new Tuple<Argel, Argel_Commande>(argel, argelcommandeFails);
                _cache.cleanCache();
                return View("~/Views/Business/EditParDateButoire.cshtml", viewModel);
            }
                
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCommande(int easycode, string cmdRef)
        {
            var (success, obj) = await _edit.DeleteCommande(easycode, cmdRef);
            if (success)
            {
                TempData["commandeDeleted"] = "true";
            }
            else
            {
                TempData["commandeDeleted"] = "false";
            }
            // le mt_cde doit etre mis a jour apres la suppression
            return RedirectToAction("Edit", "EditParDateButoir", new { id = easycode });
        }
    }
}
