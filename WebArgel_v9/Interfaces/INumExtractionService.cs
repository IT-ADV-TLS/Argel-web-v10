using WebArgel_v9.DTO;

namespace WebArgel_v9.Interfaces
{
    public interface INumExtractionService
    {
        Task GenerateNumExtractionAsync();
        Task<DailyRecordDto> GetNumExtraction();
    }
}
