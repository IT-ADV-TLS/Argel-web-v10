using System.Data;
using WebArgel_v9.DTO;
using WebArgel_v9.Models;

namespace WebArgel_v9.Interfaces
{
    public interface IProspectionsImportService
    {
        Task<DataTable> ProcessExcelAsync(IFormFile file, string type);
        Task<DataTable> ProcessExcelXLSAsync(IFormFile file, string type);
        Task<DataTable> SearchTourneesAsync(TourneesSearchDTO dto);
        Task<Argel_Tournee?> GetTourneeAsync(DateTime dateLivraison, string secteur, string tournee);
        Task UpdateTourneeAsync(Argel_Tournee model);
        Task AddTourneeAsync(Argel_Tournee model);
    }
}