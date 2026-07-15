using System.Data;
using System.Text;
using ClosedXML.Excel;
using ExcelDataReader;
using Microsoft.EntityFrameworkCore;
using WebArgel_v9.DTO;
using WebArgel_v9.Helpers;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;

namespace WebArgel_v9.Services
{
    public class ProspectionsImportService :IProspectionsImportService
    {
        private readonly DatabaseService _db;
        private readonly AppDbContext _context;

        public ProspectionsImportService(DatabaseService db, AppDbContext context)
        {
            _db = db;
            _context = context;
        }

        /// <summary>
        /// ClosedXML
        /// It only works with the .xlsx extension.
        /// Import file
        /// </summary>
        /// <param name="file"></param>
        public async Task<DataTable> ImportToDataTableAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Fichier Excel invalide.");

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            stream.Position = 0;

            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheets.First();

            var table = new DataTable(worksheet.Name);
            var rows = worksheet.RangeUsed()?.RowsUsed().ToList();

            if (rows == null || rows.Count == 0)
                return table;

            foreach (var cell in rows.First().CellsUsed())
                table.Columns.Add(cell.GetString().Trim());

            foreach (var row in rows.Skip(1))
            {
                var dataRow = table.NewRow();

                for (int i = 0; i < table.Columns.Count; i++)
                    dataRow[i] = row.Cell(i + 1).GetValue<string>()?.Trim();

                table.Rows.Add(dataRow);
            }

            return table;
        }
        private List<TourneesClientPDTO> MapClientP(DataTable table)
        {
            var result = new List<TourneesClientPDTO>();

            foreach (DataRow row in table.Rows)
            {
                var dto = new TourneesClientPDTO
                {
                    Centre = row["Centre"]?.ToString(),
                    LieuxAProspecter = row["Lieux à Prospecter"]?.ToString(),
                    IrisOuRues = row["Iris_ou_Rues"]?.ToString(),
                    CP = row["C.P."]?.ToString(),
                    TypePotentiel = row["Type Potentiel"]?.ToString(),
                    Secteur = row["Secteur"]?.ToString(),
                    NumTournc = row["NumTournc"]?.ToString(),
                    Livreur = row["Livreur"]?.ToString(),
                    LieuDeLivraison = row["Lieu de livraison"]?.ToString(),

                    DateButoir = row["Date Butoir"]?.ToString(),

                    Soir = row["Soir"]?.ToString(),

                    Contraintes = row["Contraintes"]?.ToString(),

                    DateLivraison = row["Date Livraison"]?.ToString(),
                    ClientRealises = row["Client réalisés"]?.ToString(),
                    NbFichesAuDepart = row["Nb Fiches au départ"]?.ToString(),
                    NbFichesExploitees = row["Nb Fiches exploitées"]?.ToString(),
                    CaHtCentreAppel = row["Ca. HT Centre d'Appel"]?.ToString(),
                    CaHtRealise = row["CA HT Réalisé"]?.ToString(),
                    ClientsCommandes = row["Clients Commandés"]?.ToString(),
                    CentreAppel = row["Centre Appel"]?.ToString(),
                    Catalogue = row["Catalogue"]?.ToString(),
                    DateDerniereProspection = row["Date Dernière Prospection"]?.ToString(),
                    NbDansMois = row["Nb Dans Mois"]?.ToString(),
                    ProchaineLivrLe = row["Prochaine Livr le"]?.ToString(),
                };
                result.Add(dto);
            }
            return result;
        }
        private List<ClientFuqDTO> MapClientFuq(DataTable table)
        {
            var result = new List<ClientFuqDTO>();

            foreach (DataRow row in table.Rows)
            {
                var dto = new ClientFuqDTO
                {
                    Centre = row["Centre"]?.ToString(),
                    LieuxAProspecter = row["Lieux à Prospecter"]?.ToString(),
                    Insee = row["Insee"]?.ToString(),
                    IrisOuRues = row["Iris_ou_Rues"]?.ToString(),
                    IdRues = row["Id.Rues"]?.ToString(),
                    CP = row["C.P."]?.ToString(),
                    TypeTel = row["Type tel"]?.ToString(),
                    Secteur = row["Secteur"]?.ToString(),
                    NumTournc = row["NumTournc"]?.ToString(),
                    Livreur = row["Livreur"]?.ToString(),
                    LieuDeLivraison = row["Lieu de livraison"]?.ToString(),
                    DateDesRDV = row["Date des RDV"]?.ToString(),
                    DateButoir = row["Date Butoir"]?.ToString(),
                    Soir = row["Soir"]?.ToString(),
                    Contraintes = row["Contraintes"]?.ToString(),
                    DateLivraison = row["Date Livraison"]?.ToString(),
                    RelivraisonLe = row["Relivraison Le"]?.ToString(),
                    Cycle = row["Cycle"]?.ToString(),
                    NbDansMois = row["Nb Dans Mois"]?.ToString(),
                    CentreAppel = row["Centre Appel"]?.ToString(),
                    ClientsCommandes = row["Clients Commandés"]?.ToString(),
                    ClientRealises = row["Client réalisés"]?.ToString(),
                    NbFichesAuDepart = row["Nb Fiches au départ"]?.ToString(),
                    NbFichesExploitees = row["Nb Fiches exploitées"]?.ToString(),
                    CaHtCentreAppel = row["Ca. HT Centre d'Appel"]?.ToString(),
                    CaHtRealise = row["CA HT Réalisé"]?.ToString()
                };

                result.Add(dto);
            }

            return result;
        }
        private Dictionary<string, string?> NormalizeSecteur(string? secteur)
        {
            return new Dictionary<string, string?>
            {
                ["Secteur"] = secteur?.Length > 4 ? secteur[..4] : secteur,
                ["LibSecteur"] = secteur?.Length > 5 ? secteur[5..] : null
            };
        }
        private Dictionary<string, string?> NormalizeTournee(string? tournee)
        {
            return new Dictionary<string, string?>
            {
                ["Tournee"] = tournee?.Length > 2 ? tournee[..2] : tournee,
                ["LibTournee"] = tournee?.Length > 4 ? tournee[4..] : null
            };
        }
        private Dictionary<string, string?> NormalizeLivreur(string? livreur)
        {
            return new Dictionary<string, string?>
            {
                ["Livreur"] = livreur?.Length > 4 ? livreur[..4] : livreur,
                ["LibLivreur"] = livreur?.Length > 5 ? livreur[5..] : null
            };
        }
        private DataTable TourneesPTreatment(List<TourneesClientPDTO> ListOfTournees)
        {
            var result = ListOfTournees
                .Select(x => new
                {
                    DateLivraison = x.DateLivraison,
                    Secteur = NormalizeSecteur(x.Secteur)["Secteur"],
                    Lib_secteur = NormalizeSecteur(x.Secteur)["LibSecteur"],
                    Tournee = NormalizeTournee(x.NumTournc)["Tournee"],
                    Lib_tournee = NormalizeTournee(x.NumTournc)["LibTournee"],
                    LieuxProspection = x.LieuxAProspecter,
                    Contraintes = x.Contraintes,
                    Centre = x.Centre,
                    Livreur = NormalizeLivreur(x.Livreur)["Livreur"],
                    Lib_Livreur = NormalizeLivreur(x.Livreur)["LibLivreur"],
                    Lieu_Livraison = x.LieuDeLivraison,
                    DateButoir = x.DateButoir,
                    nb_commande = DBNull.Value // 'nb_commande' corresponds to 'cmd' in Excel
                })
                .ConvertToDataTable();
            return result;
        }
        private DataTable TourneesFuqTreatment(List<ClientFuqDTO> ListOfTournees)
        {
            var result = ListOfTournees
                .Select(x => new
                {
                    DateLivraison = x.DateLivraison,
                    Secteur = NormalizeSecteur(x.Secteur)["Secteur"],
                    Lib_secteur = NormalizeSecteur(x.Secteur)["LibSecteur"],
                    Tournee = NormalizeTournee(x.NumTournc)["Tournee"],
                    Lib_tournee = NormalizeTournee(x.NumTournc)["LibTournee"],
                    LieuxProspection = x.LieuxAProspecter,
                    Contraintes = x.Contraintes,
                    Centre = x.Centre,
                    Livreur = NormalizeLivreur(x.Livreur)["Livreur"],
                    Lib_Livreur = NormalizeLivreur(x.Livreur)["LibLivreur"],
                    Lieu_Livraison = x.LieuDeLivraison,
                    DateButoir = x.DateButoir,
                    nb_commande = DBNull.Value // 'nb_commande' corresponds to 'cmd' in Excel
                })
                .ConvertToDataTable();
            return result;
        }

        /// <summary>
        /// File extension xlsx
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public async Task<DataTable> ProcessExcelAsync(IFormFile file, string type)
        {
            DataTable table = await ImportToDataTableAsync(file);

            DataTable result = type.ToLower() switch
            {
                "clientp" => await ProspectsClientP(table),
                "fuq" => await FuqProspects(table),
                _ => throw new ArgumentException("Type invalide.")
            };

            await _db.SaveToDatabaseAsync("Argel_Tournees", result);

            return result;
        }

        /// <summary>
        /// XLs extention
        /// ExcelDataReader
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<DataTable> ImportXlsToDataTableAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Fichier Excel invalide.");

            using var stream = new MemoryStream();

            await file.CopyToAsync(stream);

            stream.Position = 0;

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            using var reader = ExcelReaderFactory.CreateBinaryReader(stream);

            var result = reader.AsDataSet(new ExcelDataSetConfiguration
            {
                ConfigureDataTable = _ => new ExcelDataTableConfiguration
                {
                    UseHeaderRow = true
                }
            });

            return result.Tables[0];
        }
        /// <summary>
        /// file extension xls
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public async Task<DataTable> ProcessExcelXLSAsync(IFormFile file, string type)
        {
            DataTable table = await ImportXlsToDataTableAsync(file);

            DataTable result = type.ToLower() switch
            {
                "clientp" => await ProspectsClientP(table),
                "fuq" => await FuqProspects(table),
                _ => throw new ArgumentException("Type invalide.")
            };

            await _db.SaveToDatabaseAsync("Argel_Tournees", result);

            return result;
        }
        private async Task<DataTable> FuqProspects(DataTable table)
        {
            DataTable result = new DataTable();
            List<ClientFuqDTO> ListTourneesFuq = MapClientFuq(table);
            result = TourneesFuqTreatment(ListTourneesFuq);
            return result;
        }
        private async Task<DataTable> ProspectsClientP(DataTable table)
        {
            DataTable result = new DataTable();
            List<TourneesClientPDTO> ListTourneesP = MapClientP(table);
            result = TourneesPTreatment(ListTourneesP);
            return result;
        }

        public async Task<DataTable> SearchTourneesAsync(TourneesSearchDTO dto)
        {
            IQueryable<Argel_Tournee> query = _context.Argel_Tournees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(dto.Centre))
            {
                query = query.Where(x => x.Centre == dto.Centre);
            }

            if (!string.IsNullOrWhiteSpace(dto.Secteur))
            {
                query = query.Where(x => x.Secteur == dto.Secteur);
            }

            if (!string.IsNullOrWhiteSpace(dto.Tournee))
            {
                query = query.Where(x => x.Tournee == dto.Tournee);
            }

            if (!string.IsNullOrWhiteSpace(dto.DateButoir))
            {
                DateTime dateButoir = DateTime.Parse(dto.DateButoir);

                query = query.Where(x =>x.DateButoir.Date == dateButoir.Date);
            }
            if (!string.IsNullOrWhiteSpace(dto.DateLivraison))
            {
                DateTime dateLivraison = DateTime.Parse(dto.DateLivraison);

                query = query.Where(x => x.DateLivraison.Date == dateLivraison.Date);
            }
            if (!string.IsNullOrWhiteSpace(dto.Livreur))
            {
                query = query.Where(x => x.Livreur == dto.Livreur);
            }
            if (!string.IsNullOrWhiteSpace(dto.LieuLivraison))
            {
                query = query.Where(x => x.Lieu_Livraison == dto.LieuLivraison);
            }
            if (!string.IsNullOrWhiteSpace(dto.LibSecteur))
            {
                query = query.Where(x => x.Lib_secteur == dto.LibSecteur);
            }
            if (!string.IsNullOrWhiteSpace(dto.LibTournee))
            {
                query = query.Where(x => x.Lib_tournee == dto.LibTournee);
            }
            if (!string.IsNullOrWhiteSpace(dto.LieuLivraison))
            {
                query = query.Where(x => x.Lieu_Livraison == dto.LieuLivraison);
            }
            if (!string.IsNullOrWhiteSpace(dto.LibLivreur))
            {
                query = query.Where(x => x.Lib_Livreur == dto.LibLivreur);
            }
            if (!string.IsNullOrWhiteSpace(dto.NbCommandes))
            {
                int nbCommandes = int.Parse(dto.NbCommandes);
                query = query.Where(x => x.nb_commande == nbCommandes);
            }
            if (!string.IsNullOrWhiteSpace(dto.Contraintes))
            {
                query = query.Where(x => x.Contraintes == dto.Contraintes);
            }
            var data = await query.ToListAsync();

            return data.ConvertToDataTable();
        }

        /// <summary>
        /// get tournee by PK
        /// </summary>
        /// <param name="dateLivraison"></param>
        /// <param name="secteur"></param>
        /// <param name="tournee"></param>
        /// <returns></returns>
        public async Task<Argel_Tournee?> GetTourneeAsync(DateTime dateLivraison, string secteur, string tournee)
        {
            return await _context.Argel_Tournees.FirstOrDefaultAsync(x => x.DateLivraison.Date == dateLivraison.Date && x.Secteur.Trim() == secteur.Trim() && x.Tournee.Trim() == tournee.Trim());
        }
        public async Task UpdateTourneeAsync(Argel_Tournee model)
        {
            Argel_Tournee? entity = await GetTourneeAsync(model.DateLivraison, model.Secteur, model.Tournee);

            if (entity == null)
                return;

            entity.DateLivraison = model.DateLivraison;
            entity.Secteur = model.Secteur;
            entity.Lib_secteur = model.Lib_secteur;
            entity.Tournee = model.Tournee;
            entity.Lib_tournee = model.Lib_tournee;
            entity.LieuxProspection = model.LieuxProspection;
            entity.Contraintes = model.Contraintes;
            entity.Centre = model.Centre;
            entity.Livreur = model.Livreur;
            entity.Lib_Livreur = model.Lib_Livreur;
            entity.Lieu_Livraison = model.Lieu_Livraison;
            entity.DateButoir = model.DateButoir;
            entity.nb_commande = model.nb_commande;
            entity.x = model.x;
            entity.Prochaine_Livr = model.Prochaine_Livr;
            _context.Argel_Tournees.Update(entity);
            await _context.SaveChangesAsync();
        }
        public async Task AddTourneeAsync(Argel_Tournee model)
        {
            await _context.Argel_Tournees.AddAsync(model);
            await _context.SaveChangesAsync();
        }
    }
}
