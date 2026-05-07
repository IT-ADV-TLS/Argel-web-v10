using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebArgel_v9.Helpers;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;

namespace WebArgel_v9.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;
        private readonly IStatisticsService _statisticsService;
        private readonly ICacheService _cache;
        public HomeController(ILogger<HomeController> logger, AppDbContext dbContext, IStatisticsService statisticsService, ICacheService cache)
        {
            _logger = logger;
            _context = dbContext;
            _statisticsService = statisticsService;
            _cache = cache;
        }

        public IActionResult Index()
        {
           _statisticsService.GetDashboard(out int commandesParMois, out int commandesParJours, out int horsContraintesJours, out double somme);
            ViewData["commandesParMois"] = commandesParMois;
            ViewData["commandesParJours"] = commandesParJours;
            ViewData["horsContraintesJours"] = horsContraintesJours;
            ViewData["pannierMoyenne"] = somme;

            return View();
        }
        [HttpPost]
        public IActionResult GetPanier(DateTime date, string cp, string etat)
        {
            var panier = _statisticsService.GetPanierMoyen(date, cp, etat);
            ViewBag.Date = date.ToString("yyyy-MM-dd");
            ViewBag.Cp = cp;
            ViewBag.Etat = etat;
            ViewBag.Panier = panier;
            ViewBag.ShowModal = true;
            return View("Index");
        }
        [HttpGet]
        public IActionResult Reset(string key)
        {
            _cache.cleanCache();
            return RedirectToAction("Index");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
