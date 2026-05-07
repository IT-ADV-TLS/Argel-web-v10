using WebArgel_v9.DTO;

namespace WebArgel_v9.Interfaces
{
    public interface IExtractClientService
    {
        byte[] ExportCLIFile(IEnumerable<CLIRecord> data);
        byte[] ExportDETFile(IEnumerable<DETRecord> data, int numExtraction);
    }
}
