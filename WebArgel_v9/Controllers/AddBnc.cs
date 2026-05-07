using Microsoft.AspNetCore.Mvc;
using WebArgel_v9.Constants;
using WebArgel_v9.Helpers;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;

namespace WebArgel.Controllers
{
    public class AddBnc : Controller
    {
        private readonly IAddBncService _addBncService;
        private readonly DatabaseService _db;
        public AddBnc(DatabaseService db, IAddBncService addBncService)
        {
            _db = db;
            _addBncService = addBncService;
        }

        [HttpGet]
        public async Task<IActionResult> AddBncd(int easycode, DateTime? dateLivraison)
        {
            var param = new Dictionary<string, object>()
            {
                { "@easycode", easycode}
            };
            int year = 0;
            if (dateLivraison.HasValue)
                year = dateLivraison.Value.Year;
            var parameters = new Dictionary<string, object>()
            {
                { "@year", year},
                { "@dateLivraison", dateLivraison.Value},
            };
            var res = _db.ExecuteQuery(SqlQueries.fillCategorie, parameters);
            var ac = _db.ExecuteQuery(SqlQueries.ArgelCommandNewBnc, param);
            if (ac == null || ac.Count == 0)
            {

                ac = _db.ExecuteQuery(SqlQueries.ArgelCommandNewBncCover, param); // a verifier mazelt
            }
            ViewBag.Data = ac;
            ViewBag.ComboData = res;
            // le montant doit etre mis a jour tres important !!!
            return View("~/Views/BonCommande/AddBnc.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> AddBncd(ArgelCommande argelcommande)
        {
            if (!ModelState.IsValid)
                return View();
            var dateLivraison = argelcommande.DateLivraison;
            var year = dateLivraison.Year;
            var param = new Dictionary<string, object>()
            {
                {"@DateLivraison", dateLivraison},
                {"@year", year},
            };
            ViewBag.ComboData = _db.ExecuteQuery(SqlQueries.fillCategorie, param);
            _addBncService.AddBonCommande(argelcommande);
            await _addBncService.updateMtcde(argelcommande.Easycode);
            TempData["SuccessMessage"] = "✅ Mise à jour effectuée avec succès.";
            return RedirectToAction("Edit", "EditParDateButoir", new { id = argelcommande.Easycode.ToString() });
        }
        [HttpGet]
        public Task<IActionResult> searchProduit(string categorie, DateTime? dateLivraison)
        {
            int year = 0;
            if (dateLivraison.HasValue)
                year = dateLivraison.Value.Year;
            var parameters = new Dictionary<string, object>()
            {
                { "@year", year},
                { "@dateLivraison", dateLivraison.Value},
                { "@categorie", categorie},
            };
            var res = _db.ExecuteQuery(SqlQueries.searchByCategorie, parameters);
            return null;
        }
        [HttpGet]
        public JsonResult fillProductByCat(string categorie, DateTime? dateLivraison)
        {
            int year = 0;
            if (dateLivraison.HasValue)
                year = dateLivraison.Value.Year;
            var param = new Dictionary<string, object>()
            {
                { "@categorie", categorie },
                { "@year", year},
                { "@dateLivraison", dateLivraison.Value},
            };
            var res = _db.ExecuteQuery(SqlQueries.searchByCategorie, param);
            return Json(res);
        }
        [HttpGet]
        public async Task<JsonResult> FilterByRef(string refKey, string dateLivraison)
        {
            var res = await _addBncService.FilterByRefAsync(refKey, dateLivraison);
            ViewBag.ByRefKey = res;
            return Json(res);
        }
    }
}
