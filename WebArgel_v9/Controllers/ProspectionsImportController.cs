using System.Data;
using Microsoft.AspNetCore.Mvc;
using WebArgel_v9.DTO;
using WebArgel_v9.Helpers;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;

namespace WebArgel_v9.Controllers
{
    public class ProspectionsImportController : Controller
    {
        private readonly IProspectionsImportService _prospectionsImportService;
        public ProspectionsImportController(IProspectionsImportService prospectionsImportService)
        {
            _prospectionsImportService = prospectionsImportService;
        }
        [HttpGet]
        public IActionResult ImportTournees()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ImportTournees(IFormFile file, string type)
        {
            DataTable data = new DataTable();
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("", "Veuillez sélectionner un fichier Excel.");
                return View();
            }
            if (Path.GetExtension(file.FileName).ToLower() == ".xls")
                data = await _prospectionsImportService.ProcessExcelXLSAsync(file, type);
            else if(Path.GetExtension(file.FileName).ToLower() == ".xlsx")
                data = await _prospectionsImportService.ProcessExcelAsync(file, type);
            return View(data);
        }
        /*[HttpGet]
        public IActionResult ConsultTournees()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ConsultTournees(TourneesSearchDTO dto)
        {
            DataTable result =  await _prospectionsImportService.SearchTourneesAsync(dto);

            return View(result);
        }*/
        [HttpGet]
        public IActionResult ConsultTournees()
        {
            var model = new PaginationResult<DataRow>(new List<DataRow>(), 1, 10);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ConsultTournees(TourneesSearchDTO dto, int page = 1)
        {
            DataTable result = await _prospectionsImportService.SearchTourneesAsync(dto);
            var pagination =new PaginationResult<DataRow>(result.AsEnumerable(), page, 10);
            ViewBag.Search = dto;

            return View(pagination);
        }
        [HttpGet]
        public async Task<IActionResult> EditTournee(DateTime dateLivraison,string secteur,string tournee)
        {
            Argel_Tournee? model = await _prospectionsImportService.GetTourneeAsync(dateLivraison,secteur,tournee);

            if (model == null)
                return NotFound();

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> EditTournee(Argel_Tournee model)
        {
            await _prospectionsImportService.UpdateTourneeAsync(model);

            return RedirectToAction(nameof(ConsultTournees));
        }
        [HttpGet]
        public IActionResult AjouterTournee()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AjouterTournee(Argel_Tournee model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _prospectionsImportService.AddTourneeAsync(model);

            return RedirectToAction(nameof(AjouterTournee));
        }
    }
}
