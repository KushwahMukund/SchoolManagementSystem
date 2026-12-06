using ClosedXML.Excel;
using System.Data;

namespace SchoolManagementSystem2.Services.Export
{
    public class ClosedXmlExcelExportService : IExcelExportService
    {
        public byte[] ExportToExcel(DataTable dataTable, string sheetName = "Sheet1")
        {
            ArgumentNullException.ThrowIfNull(dataTable);

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(dataTable, string.IsNullOrWhiteSpace(sheetName) ? "Sheet1" : sheetName);
            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public byte[] ExportToExcel<T>(IEnumerable<T> items, string sheetName, IDictionary<string, Func<T, object?>> columnMappings)
        {
            ArgumentNullException.ThrowIfNull(items);
            ArgumentNullException.ThrowIfNull(columnMappings);

            var dt = new DataTable(string.IsNullOrWhiteSpace(sheetName) ? "Data" : sheetName);

            foreach (var col in columnMappings.Keys)
            {
                dt.Columns.Add(col, typeof(string));
            }

            foreach (var item in items)
            {
                var row = dt.NewRow();
                foreach (var mapping in columnMappings)
                {
                    var value = mapping.Value(item);
                    row[mapping.Key] = value?.ToString() ?? string.Empty;
                }
                dt.Rows.Add(row);
            }

            return ExportToExcel(dt, sheetName);
        }
    }
}
