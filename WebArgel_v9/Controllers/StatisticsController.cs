using Microsoft.AspNetCore.Mvc;
using WebArgel_v9.Interfaces;

namespace WebArgel_v9.Controllers
{
    public class StatisticsController : Controller
    {
        private readonly IStatisticsService _statistiqueService;

        public StatisticsController(IStatisticsService statistiqueService)
        {
            _statistiqueService = statistiqueService;
        }
        [HttpGet]
        public IActionResult ParDate()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ParDate(string selectedOption, DateTime? selectedDate, string selectedSource)
        {
            ViewBag.SelectedDate = selectedDate?.ToString("yyyy-MM-dd");
            ViewBag.SelectedOption = selectedOption;
            ViewBag.SelectedSource = selectedSource;
            if (string.IsNullOrEmpty(selectedOption) || selectedDate == null || string.IsNullOrEmpty(selectedSource))
            {
                ViewBag.Error = "Tous les champs sont requis.";
                return View();
            }

            var sum = _statistiqueService.sumParDate(selectedDate, selectedSource, selectedOption);
            ViewBag.sum = sum;
            var refus = _statistiqueService.refusParDate(selectedDate, selectedSource, selectedOption);
            ViewBag.refus = refus;
            var pourcentage = refus != 0 ? sum / refus : 0;
            ViewBag.pourcentage = pourcentage;
            ViewBag.GlobalEtat = _statistiqueService.globalEtat(selectedDate, selectedSource, selectedOption);
            ViewBag.ParAgent = _statistiqueService.parAgent(selectedDate, selectedSource, selectedOption);
            return View();
        }
        [HttpGet]
        public IActionResult ParMois()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ParMois(string selectedOption, string selectedMonth, string selectedSource)
        {
            ViewBag.SelectedDate = selectedMonth;
            ViewBag.SelectedSource = selectedSource;
            ViewBag.SelectedOption = selectedOption;
            if (string.IsNullOrEmpty(selectedOption) || string.IsNullOrEmpty(selectedMonth) || string.IsNullOrEmpty(selectedSource))
            {
                ViewBag.Error = "Tous les champs sont requis.";
                return View();
            }
            ViewBag.parMoisTotalCommande = _statistiqueService.parMoisTotalCommande(selectedOption, selectedMonth, selectedSource);
            ViewBag.ParMois = _statistiqueService.parMois(selectedOption, selectedMonth, selectedSource);
            return View();
        }
    }
}
