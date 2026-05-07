namespace WebArgel_v9.Interfaces
{
    public interface IExportService
    {
        byte[] ExportToExcel(List<Dictionary<string, object>> data);
        byte[] ExportToPdf(List<Dictionary<string, object>> data);
    }
}
