using Microsoft.AspNetCore.Mvc;
using WebArgel_v9.Constant;
using WebArgel_v9.Constants;
using WebArgel_v9.Interfaces;

namespace WebArgel_v9.Controllers
{
    public class ExportController : Controller
    {
        private readonly ICacheService _cache;
        private readonly IExportService _exportService;
        private string userKey => User?.Identity?.Name;
        public ExportController(ICacheService cacheService, IExportService exportService)
        {
            _cache = cacheService;
            _exportService = exportService;
        }
        [HttpGet]
        public IActionResult ExportExcel(string reportType, string param)
        {
            string cacheKey = reportType + ConstantsVariables.DELIMITER + userKey + ConstantsVariables.DELIMITER + param;
            var data = _cache.GetOrSet(
                cacheKey,
                () => new List<Dictionary<string, object>>()
            );

            if (data == null || data.Count == 0)
                return NotFound("Aucune donnée à exporter.");

            var bytes = _exportService.ExportToExcel(data);
            return File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"{cacheKey}.xlsx");
        }

        [HttpGet]
        public IActionResult ExportPdf(string reportType, string param)
        {
            var cacheKey = reportType + ConstantsVariables.DELIMITER + userKey + ConstantsVariables.DELIMITER +param;
            var data = _cache.GetOrSet(
                cacheKey,
                () => new List<Dictionary<string, object>>()
            );

            if (data == null || data.Count == 0)
                return NotFound("Aucune donnée à exporter.");

            var bytes = _exportService.ExportToPdf(data);
            return File(bytes, "application/pdf", $"{cacheKey}.pdf");
        }
    }
}
