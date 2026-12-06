using System.Data;

namespace SchoolManagementSystem2.Services.Export
{
    public interface IExcelExportService
    {
        /// <summary>
        /// Exports a DataTable to an Excel (.xlsx) file byte array.
        /// </summary>
        byte[] ExportToExcel(DataTable dataTable, string sheetName = "Sheet1");

        /// <summary>
        /// Exports a collection of objects to an Excel (.xlsx) file byte array based on specified columns.
        /// </summary>
        byte[] ExportToExcel<T>(IEnumerable<T> items, string sheetName, IDictionary<string, Func<T, object?>> columnMappings);
    }
}
