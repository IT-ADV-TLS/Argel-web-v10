using Microsoft.AspNetCore.Mvc;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;

namespace WebArgel_v9.Controllers
{
    public class EditParTourneeController : Controller
    {
        private readonly IEditService _edit;
        private readonly IArgelUpdateService _argelUpdateService;
        public EditParTourneeController(IEditService edit, IArgelUpdateService argelUpdateService)
        {
            _edit = edit;
            _argelUpdateService = argelUpdateService;
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _edit.GetByIdAsync(id);
            var argelcommande = await _edit.GetByIdCommande(id);
            var ac = await _edit.getAllCommandeByEasyCode(id);
            if (entity == null)
                return NotFound();
            //var data = await _edit.g
            ViewData["Data"] = ac;
            var model = Tuple.Create(entity, argelcommande);
            return View("~/Views/Business/EditParTournee.cshtml", model);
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
                TempData["SuccessMessage"] = "✅ Mise à jour effectuée avec succès.";
                ViewData["Data"] = data;
                return RedirectToAction("ParTournee", "Recherche");
            }

            Tuple<Argel, Argel_Commande> viewModel = new Tuple<Argel, Argel_Commande>(argel, argelCommande);
            return View("~/Views/Bussines/EditParTournee.cshtml", viewModel);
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
            return RedirectToAction("Edit", "EditParTournee", new { id = easycode });
        }
    }
}
