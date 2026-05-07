using Microsoft.AspNetCore.Mvc;
using WebArgel_v9.Constants;
using WebArgel_v9.DTO;
using WebArgel_v9.Helpers;
using WebArgel_v9.Interfaces;

namespace WebArgel_v9.Controllers
{
    public class ExtractClientController : Controller
    {
        private readonly IExtractClientService _extractClientService;
        private readonly DatabaseService _databaseService;
        private readonly INumExtractionService _NumExtractionService;
        private readonly IFileSaveNetworkService _fileSaveService;

        public ExtractClientController(IExtractClientService extractClientService, DatabaseService databaseService, INumExtractionService numExtractionService, IFileSaveNetworkService fileSaveService)
        {
            _extractClientService = extractClientService;
            _databaseService = databaseService;
            _NumExtractionService = numExtractionService;
            _fileSaveService = fileSaveService;
        }
        public async Task<IActionResult> ExportCLIFile()
        {
            var parameters = new Dictionary<string, object> { { "@DateButoir", DateTime.Today.ToString("yyyy-MM-dd") } };
            
            var data = _databaseService.ExecuteQuery(SqlQueries.CLICommand, parameters);
            var records = new List<CLIRecord>();

            foreach (var row in data)
            {
                var record = new CLIRecord
                {
                    NumClient = DictionaryExtensions.GetString(row, "NumClient"),
                    Civilite = DictionaryExtensions.GetString(row, "Civilite"),
                    Nom = DictionaryExtensions.GetString(row, "Nom"),
                    Prenom = DictionaryExtensions.GetString(row, "Prenom"),
                    Adresse = DictionaryExtensions.GetString(row, "Adresse"),
                    Detail_ADR = DictionaryExtensions.GetString(row, "Detail_ADR"),
                    CodePostal = DictionaryExtensions.GetString(row, "CodePostal"),
                    Ville = DictionaryExtensions.GetString(row, "Ville"),
                    telephone = DictionaryExtensions.GetString(row, "telephone"),
                    Fax = DictionaryExtensions.GetString(row, "Fax"),
                    Secteur = DictionaryExtensions.GetString(row, "Secteur"),
                    Tournee = DictionaryExtensions.GetString(row, "Tournee"),
                    Datelivraison = DictionaryExtensions.GetString(row, "Datelivraison"),
                    CodeArgel = DictionaryExtensions.GetString(row, "CodeArgel"),
                    DebutLiv = DictionaryExtensions.GetString(row, "Debut_Liv"),
                    FinLiv = DictionaryExtensions.GetString(row, "Fin_Liv"),
                };
                records.Add(record);
            }
            var fileContent = _extractClientService.ExportCLIFile(records);
            DailyRecordDto dailyRecord = await _NumExtractionService.GetNumExtraction();
            int numExtraction = dailyRecord.num_Extraction;
            string fileName = $"CLI{numExtraction}.txt";
            _fileSaveService.SaveFile(fileContent, fileName);
            //return File(fileContent, "text/plain", $"CLI{numExtraction}.txt");
            TempData["SuccessFileSave"] = "Fichier généré avec succès";
            return RedirectToAction("Index", "Home");
        }
        public async Task<IActionResult> ExportDETFile()
        {
            var parameters = new Dictionary<string, object>{ { "@DateButoir", DateTime.Today.ToString("yyyy-MM-dd") } };

            var data = _databaseService.ExecuteQuery(SqlQueries.DETCommande, parameters);
            var records = new List<DETRecord>();

            foreach (var row in data)
            {
                var record = new DETRecord
                {
                    Site = DictionaryExtensions.GetString(row,"Site"),
                    NumCommande = DictionaryExtensions.GetString(row, "NumCommande"),
                    NumClient = DictionaryExtensions.GetString(row,"NumClient"),
                    TA = DictionaryExtensions.GetString(row, "TA"),
                    Secteur = DictionaryExtensions.GetString(row, "secteur"),
                    Tournee = DictionaryExtensions.GetString(row, "tournee"),
                    Livreur = DictionaryExtensions.GetString(row, "livreur"),
                    DateButoir = DictionaryExtensions.GetString(row, "dateButoir"),
                    Datelivraison = DictionaryExtensions.GetString(row, "dateLiv"),
                    refP = DictionaryExtensions.GetString(row, "ref"),
                    Quantite = DictionaryExtensions.GetString(row, "quantite"),
                    LibelleTournee = DictionaryExtensions.GetString(row, "lib_tournee"),
                    Lieu_Liv = DictionaryExtensions.GetString(row, "lieu_livraison"),
                };

                records.Add(record);
            }
            //var fileContent = _extractClientService.ExportDETFile(records);
            DailyRecordDto dailyRecord = await _NumExtractionService.GetNumExtraction();
            int numExtraction = dailyRecord.num_Extraction;
            var fileContent = _extractClientService.ExportDETFile(records, numExtraction);
            string fileName = $"DET{numExtraction}.txt";
            _fileSaveService.SaveFile(fileContent, fileName);
            TempData["SuccessFileSave"] = "Fichier généré avec succès";
            return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        public async Task<IActionResult> Generate()
        {
            await _NumExtractionService.GenerateNumExtractionAsync();
            TempData["Extraction"] = "true";
            return RedirectToAction("Index", "Home");
        }
    }
}
