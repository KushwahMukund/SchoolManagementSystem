namespace SchoolManagementSystem2.Services.Import
{
    public enum BulkImportEntity
    {
        Teacher,
        Student,
        Subject,
        ClassRoom,
        ClassRoomStudent,
        TimeTable
    }

    public class BulkImportRowError
    {
        public int RowNumber { get; set; }
        public string Identifier { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class BulkImportResult
    {
        public string Entity { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public int TotalRows { get; set; }
        public int InsertedCount { get; set; }
        public int SkippedCount { get; set; }
        public int FailedCount { get; set; }
        public List<BulkImportRowError> Errors { get; set; } = new();
    }

    public class BulkImportTemplateSpec
    {
        public BulkImportEntity Entity { get; set; }
        public string Key => Entity.ToString();
        public string DisplayName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string[] Headers { get; set; } = Array.Empty<string>();
        public string[] RequiredHeaders { get; set; } = Array.Empty<string>();
        public string[] SampleRow { get; set; } = Array.Empty<string>();
        public string? Notes { get; set; }
    }
}
