using Microsoft.AspNetCore.Mvc;
using WebArgel_v9.Constants;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Helpers;
using WebArgel_v9.Constant;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System;
namespace WebArgel_v9.Controllers
{
    public class RechercheController : Controller
    {
        private readonly DatabaseService _databaseService;
        private readonly IRechercheService _rechercheService;
        private readonly IExportService _export;
        private readonly ICacheService _cache;
        public RechercheController(DatabaseService databaseService, IRechercheService rechercheService, IExportService export, ICacheService cache)
        {
            _databaseService = databaseService;
            _rechercheService = rechercheService;
            _export = export;
            _cache = cache;
        }
        [HttpGet]
        public IActionResult ParDateButoir(DateTime? date, string selectedSource, int pageSize, bool isCustomPageSize, int page = 1)
        {
            //const int pageSize = 15;
            pageSize = pageSize <= 0 ? 15 : pageSize;
            page = isCustomPageSize == true ? 1 : page;
            ViewBag.HasSearched = date.HasValue;
            ViewBag.SelectedDate = date?.ToString("yyyy-MM-dd");
            ViewBag.SelectedSource = selectedSource;
            ViewBag.PageSize = pageSize;
            string searchType = "ParDateButoir";
            string username = User.Identity.Name;
            if (!date.HasValue)
                return View(new PaginationResult<Dictionary<string, object>>(new List<Dictionary<string, object>>(), page, pageSize));
            var total = _databaseService.ExecuteQuery(SqlQueries.nombreCommandeTotal, new() { ["@selectedDate"] = date.Value.ToString("dd-MM-yyyy"), ["@selectedSource"] = selectedSource });
            //ViewBag.nbGlobalCommande = total[0]["total"].ToString();
            string param = date?.ToString("yyyy-MM-dd") + "_" + selectedSource;
            string cacheKey = _rechercheService.GetCacheKey(searchType, param, username);
            _cache.Remove(cacheKey);
            string butoirSearchSql = SqlQueries.ParDateButoir;
            if(!string.IsNullOrWhiteSpace(selectedSource.Trim()))
            {
                butoirSearchSql = SqlQueries.ParDateButoirWithSource;
            }
            var result = _cache.GetOrSet(
                cacheKey,
                () => _databaseService.ExecuteQuery(butoirSearchSql, new() { ["@selectedDate"] = date.Value.ToString("dd-MM-yyyy"), ["@selectedSource"] = selectedSource })
            );
            ViewBag.nbGlobalCommande = result?.Count.ToString();
            var paginated = new PaginationResult<Dictionary<string, object>>(result, page, pageSize);

            return View(paginated);
        }

        [HttpGet]
        public IActionResult ParDateLivraison(DateTime? date, string selectedSource, int pageSize, bool isCustomPageSize, int page = 1)
        {
            //const int pageSize = 10;
            pageSize = pageSize <= 0 ? 15 : pageSize;
            page = isCustomPageSize == true ? 1 : page;
            string searchType = "ParDateLivraison";
            string username = User.Identity.Name;
            ViewBag.HasSearched = date.HasValue;
            ViewBag.SelectedDate = date?.ToString("yyyy-MM-dd");
            ViewBag.SelectedSource = selectedSource;
            ViewBag.PageSize = pageSize;
            if (!date.HasValue)
                return View(new PaginationResult<Dictionary<string, object>>(new List<Dictionary<string, object>>(), page, pageSize));
            string param = date?.ToString("yyyy-MM-dd") + ConstantsVariables.DELIMITER + selectedSource;
            string cacheKey = _rechercheService.GetCacheKey(searchType, param, username);
            var result = _cache.GetOrSet(
                cacheKey,
                () => _databaseService.ExecuteQuery(SqlQueries.ParDateLivraison, new() { ["@date"] = date.Value.ToString("dd/MM/yyyy"), ["@selectedSource"] = selectedSource })
            );
            ViewBag.nbGlobalCommande = result?.Count.ToString();
            var paginated = new PaginationResult<Dictionary<string, object>>(result, page, pageSize);
            return View(paginated);
        }

        [HttpGet]
        public IActionResult ParDateProduction(DateTime? date, string selectedSource, int pageSize, bool isCustomPageSize, int page = 1)
        {
            //const int pageSize = 10;
            pageSize = pageSize <= 0 ? 15 : pageSize;
            page = isCustomPageSize == true ? 1 : page;
            string searchType = "ParDateProduction";
            string username = User.Identity.Name;
            ViewBag.HasSearched = date.HasValue;
            ViewBag.SelectedDate = date?.ToString("yyyy-MM-dd");
            ViewBag.SelectedSource = selectedSource;
            ViewBag.PageSize = pageSize;
            if (!date.HasValue)
                return View(new PaginationResult<Dictionary<string, object>>(new List<Dictionary<string, object>>(), page, pageSize));
            string param = date?.ToString("yyyy-MM-dd") + ConstantsVariables.DELIMITER + selectedSource;
            string cacheKey = _rechercheService.GetCacheKey(searchType, param, username);           
            var result = _cache.GetOrSet(
                cacheKey,
                () => _databaseService.ExecuteQuery(SqlQueries.ParDateProductionDefault, new() { ["@date"] = date.Value.Date, ["@selectedSource"] = selectedSource })
            );
            ViewBag.nbGlobalCommande = result?.Count.ToString();
            var paginated = new PaginationResult<Dictionary<string, object>>(result, page, pageSize);
            return View(paginated);
        }


        [HttpGet]
        public IActionResult ParTelephone(string telephone, int page = 1)
        {
            const int pageSize = 10;
            string searchType = "ParTel";
            string username = User.Identity.Name;
            ViewBag.HasSearched = !string.IsNullOrEmpty(telephone);
            ViewBag.Telephone = telephone;

            if (string.IsNullOrEmpty(telephone))
            {
                return View(new PaginationResult<Dictionary<string, object>>(new List<Dictionary<string, object>>(), page, pageSize));
            }

            telephone = telephone.Trim();
            string cacheKey = _rechercheService.GetCacheKey(searchType,telephone, username);
            var result = _cache.GetOrSet(
            cacheKey,
                () => _databaseService.ExecuteQuery(SqlQueries.ParTelephone, new() { ["@telephone"] = telephone })
            );
            var paginated = new PaginationResult<Dictionary<string, object>>(result, page, pageSize);

            return View(paginated);
        }


        [HttpGet]
        public IActionResult ParSecteur(string secteur, int page = 1)
        {
            const int pageSize = 8;

            ViewBag.HasSearched = !string.IsNullOrWhiteSpace(secteur);
            ViewBag.Secteur = secteur;

            if (string.IsNullOrWhiteSpace(secteur))
            {
                return View(new PaginationResult<Dictionary<string, object>>(new List<Dictionary<string, object>>(), page, pageSize));
            }

            string sql = SqlQueries.ParSecteur;
            var parameters = new Dictionary<string, object>
            {
                { "@secteur", secteur.Trim() }
            };

            var result = _databaseService.ExecuteQuery(sql, parameters);
            var paginated = new PaginationResult<Dictionary<string, object>>(result, page, pageSize);

            return View(paginated);
        }


        [HttpGet]
        public IActionResult ParTournee(string tournee, int page = 1)
        {
            const int pageSize = 8;

            ViewBag.HasSearched = !string.IsNullOrWhiteSpace(tournee);
            ViewBag.Tournee = tournee;

            if (string.IsNullOrWhiteSpace(tournee))
            {
                return View(new PaginationResult<Dictionary<string, object>>(new List<Dictionary<string, object>>(), page, pageSize));
            }

            string sql = SqlQueries.ParTournee;
            var parameters = new Dictionary<string, object>
            {
                { "@tournee", tournee.Trim() }
            };

            var result = _databaseService.ExecuteQuery(sql, parameters);
            var paginated = new PaginationResult<Dictionary<string, object>>(result, page, pageSize);

            return View(paginated);
        }


        [HttpGet]
        public IActionResult ParEasyCode(string easycode, int page = 1)
        {
            const int pageSize = 8;
            string searchType = "ParEasyCode";
            string username = User.Identity.Name;
            ViewBag.HasSearched = !string.IsNullOrWhiteSpace(easycode);
            ViewBag.EasyCode = easycode;

            if (string.IsNullOrWhiteSpace(easycode))
            {
                return View(new PaginationResult<Dictionary<string, object>>(new List<Dictionary<string, object>>(), page, pageSize));
            }
            string cacheKey = _rechercheService.GetCacheKey(searchType, easycode, username);
            var result = _cache.GetOrSet(
            cacheKey,
                () => _databaseService.ExecuteQuery(SqlQueries.ParEasyCode, new() { ["@easycode"] = easycode })
            );
            var paginated = new PaginationResult<Dictionary<string, object>>(result, page, pageSize);

            return View(paginated);
        }
        [HttpGet]
        public IActionResult ParTA(string TA, int page = 1)
        {
            const int pageSize = 8;

            ViewBag.HasSearched = !string.IsNullOrWhiteSpace(TA);
            ViewBag.TA = TA;

            if (string.IsNullOrWhiteSpace(TA))
            {
                return View(new PaginationResult<Dictionary<string, object>>(new List<Dictionary<string, object>>(), page, pageSize));
            }

            string cacheKey = "ParTA" + ConstantsVariables.DELIMITER + User?.Identity?.Name;
            var result = _cache.GetOrSet(
            cacheKey,
                () => _databaseService.ExecuteQuery(SqlQueries.ParTA, new() { ["@Agent"] = TA })
            );
            var paginated = new PaginationResult<Dictionary<string, object>>(result, page, pageSize);

            return View(paginated);
        }

    }

}
