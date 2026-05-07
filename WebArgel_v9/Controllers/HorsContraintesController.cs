using Microsoft.AspNetCore.Mvc;
using WebArgel_v9.Constant;
using WebArgel_v9.Constants;
using WebArgel_v9.Helpers;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;
using WebArgel_v9.Services;

namespace WebArgel_v9.Controllers
{
    public class HorsContraintesController : Controller
    {
        private readonly DatabaseService _databaseService;
        private readonly IHorsContraintes _horsContraintes;
        private readonly ICacheService _cache;
        

        //private readonly IExportService _exportService;

        public HorsContraintesController(DatabaseService databaseService, IHorsContraintes horsContraintes, ICacheService cache)
        {
            _databaseService = databaseService;
            _horsContraintes = horsContraintes;
            _cache = cache;
        }

        [HttpGet]
        public IActionResult HorsContraintes(string selectedSource, int pageSize, bool isCustomPageSize, int page = 1)
        {
            //const int pageSize = 10;
            pageSize = pageSize <= 0 ? 15 : pageSize;
            page = isCustomPageSize == true ? 1 : page;
            ViewBag.PageSize = pageSize;
            //ViewBag.SelectedDate = date != DateTime.MinValue ? date.ToString("yyyy-MM-dd") : "";
            ViewBag.HasSearched = true;
            //string searchType = $"ParDateHC_{selectedOption}_{selectedSource}";
            ViewBag.reportType = ConstantsVariables.HCL;
            string username = User.Identity.Name;
            string cacheKey = _horsContraintes.GetCacheKey(ConstantsVariables.HCL, selectedSource, username);
            var data = _cache.GetOrSet(cacheKey, () =>
                _horsContraintes.horsContraintesList(selectedSource)
            );
            var paginated = new PaginationResult<Dictionary<string, object>>(data, page, pageSize);
            return View(paginated);
        }

        [HttpGet]
        public IActionResult HorsContraintesDate(string selectedOption, string selectedSource, DateTime date, int pageSize, bool isCustomPageSize, int page = 1)
        {
            //const int pageSize = 10;
            pageSize = pageSize <= 0 ? 15 : pageSize;
            page = isCustomPageSize == true ? 1 : page;
            ViewBag.PageSize = pageSize;
            string query = string.Empty;
            ViewBag.SelectedOption = selectedOption;
            ViewBag.SelectedSource = selectedSource;
            ViewBag.SelectedDate = date != DateTime.MinValue? date.ToString("yyyy-MM-dd") : "";
            ViewBag.HasSearched = true;
            string searchType = $"ParDateHC_{selectedOption}_{selectedSource}";
            ViewBag.reportType = searchType ;
            string username = User.Identity.Name;
            string cacheKey = _horsContraintes.GetCacheKey(searchType, date.ToString("yyyy-MM-dd"), username);
            var data = _cache.GetOrSet(cacheKey, () =>
                 _horsContraintes.horsContraintesParDate(selectedOption, selectedSource, date)
            );
            var paginated = new PaginationResult<Dictionary<string, object>>(data, page, pageSize);
            return View(paginated);
        }


        [HttpGet]
        public async Task<IActionResult> SearchByDate(string type, DateTime date, int page = 1)
        {
            const int pageSize = 10;

            var allResults = await _horsContraintes.getByDate(type, date);
            var paginated = new PaginationResult<Argel>(allResults, page, pageSize);

            ViewBag.SelectedDate = date.ToString("yyyy-MM-dd");
            ViewBag.Type = type;

            return PartialView("PartialTableHC", paginated);
        }
        [HttpGet]
        public IActionResult HorsContraintesReset(string key)
        {
            _cache.Remove(key);
            var emptyData = new List<Dictionary<string, object>>();
            var paginated = new PaginationResult<Dictionary<string, object>>(emptyData, 1, 3);
            ViewBag.PageSize = 1;
            return View("HorsContraintes", paginated);
        }
    }
}
