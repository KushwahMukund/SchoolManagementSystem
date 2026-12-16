using SchoolManagementSystem2.Services.Export;
using System.Data;
using Xunit;

namespace SchoolManagementSystem.Tests
{
    public class ExcelExportServiceTests
    {
        private readonly IExcelExportService _exportService = new ClosedXmlExcelExportService();

        [Fact]
        public void ExportToExcel_FromDataTable_GeneratesNonEmptyByteArray()
        {
            // Arrange
            var dt = new DataTable("Students");
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Email", typeof(string));
            dt.Rows.Add("Alice", "alice@example.com");
            dt.Rows.Add("Bob", "bob@example.com");

            // Act
            byte[] fileBytes = _exportService.ExportToExcel(dt, "Students");

            // Assert
            Assert.NotNull(fileBytes);
            Assert.True(fileBytes.Length > 0);
            // ZIP / XLSX magic header check (PK.. is 0x50, 0x4B)
            Assert.Equal(0x50, fileBytes[0]);
            Assert.Equal(0x4B, fileBytes[1]);
        }

        [Fact]
        public void ExportToExcel_FromGenericCollection_GeneratesValidWorkbook()
        {
            // Arrange
            var items = new List<TestItem>
            {
                new("Mathematics", 95),
                new("Physics", 88)
            };

            var columns = new Dictionary<string, Func<TestItem, object?>>
            {
                { "Subject", i => i.Name },
                { "Score", i => i.Score }
            };

            // Act
            byte[] fileBytes = _exportService.ExportToExcel(items, "Scores", columns);

            // Assert
            Assert.NotNull(fileBytes);
            Assert.True(fileBytes.Length > 0);
        }

        [Fact]
        public void ExportToExcel_WithNullDataTable_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => _exportService.ExportToExcel((DataTable)null!));
        }

        private record TestItem(string Name, int Score);
    }
}
