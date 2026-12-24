namespace SchoolManagementSystem2.Services.Import
{
    public interface IBulkImportService
    {
        IReadOnlyList<BulkImportTemplateSpec> GetSupportedEntities();
        BulkImportTemplateSpec GetTemplateSpec(BulkImportEntity entity);
        bool TryParseEntity(string? rawEntity, out BulkImportEntity entity);
        byte[] GenerateTemplateExcel(BulkImportEntity entity);
        byte[] GenerateTemplateCsv(BulkImportEntity entity);
        Task<BulkImportResult> ImportAsync(BulkImportEntity entity, Stream fileStream, string fileName, int userId);
    }
}
