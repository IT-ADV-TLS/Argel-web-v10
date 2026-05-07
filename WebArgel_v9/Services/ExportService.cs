using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ClosedXML.Excel;
using WebArgel_v9.Interfaces;

namespace WebArgel_v9.Services
{
    public class ExportService : IExportService
    {
        public byte[] ExportToExcel(List<Dictionary<string, object>> data)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Export");
            var headers = data.First().Keys.ToList();

            for (int i = 0; i < headers.Count; i++)
                worksheet.Cell(1, i + 1).Value = headers[i];

            for (int i = 0; i < data.Count; i++)
            {
                var row = data[i].Values.ToList();
                for (int j = 0; j < row.Count; j++)
                    worksheet.Cell(i + 2, j + 1).SetValue(row[j]?.ToString());
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public byte[] ExportToPdf(List<Dictionary<string, object>>? data)
        {
            var rows = data ?? new List<Dictionary<string, object>>();
            var headers = rows.Count > 0 ? rows[0].Keys.ToList() : new List<string>();

            return QuestPDF.Fluent.Document.Create(c =>
            {
                c.Page(p =>
                {
                    p.Size(PageSizes.A4);
                    p.Margin(20);
                    p.Header().Text("Export").Bold();

                    if (headers.Count == 0)
                    {
                        p.Content().Text("Aucune donnée");
                        return;
                    }

                    p.Content().Table(t =>
                    {
                        t.ColumnsDefinition(cols => { for (int i = 0; i < headers.Count; i++) cols.RelativeColumn(); });
                        t.Header(h => { foreach (var hname in headers) h.Cell().Text(hname).Bold(); });

                        foreach (var row in rows)
                            foreach (var hname in headers)
                            {
                                row.TryGetValue(hname, out var val);
                                t.Cell().Text(val?.ToString() ?? "");
                            }
                    });
                });
            }).GeneratePdf();
        }


    }
}
