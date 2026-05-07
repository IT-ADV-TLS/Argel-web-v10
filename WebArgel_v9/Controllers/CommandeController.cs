using Microsoft.AspNetCore.Mvc;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;
using WebArgel_v9.ViewModels;

namespace WebArgel_v9.Controllers
{
    public class CommandeController : Controller
    {
        private readonly ICommandService _commandService;
        public CommandeController(ICommandService commandService)
        {
            _commandService = commandService;
        }

        [HttpGet]
        public IActionResult InsertCommande() => View();
        [HttpPost]
        public async Task<IActionResult> InsertCommande(CommandeCreateVm vm) 
        {
            if (!ModelState.IsValid) return View(vm);           
            bool success = await _commandService.InsertCommandeAsync(vm.Argel, vm.Commande);
            if (success)
            {
                TempData["Success"] = "true";
                return RedirectToAction("InsertCommande");
            }
            else
            {
                TempData["Success"] = "false";
                return RedirectToAction("InsertCommande");
            }
        }
    }
}
