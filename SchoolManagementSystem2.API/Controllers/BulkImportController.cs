using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Services.Import;
using System.Security.Claims;

namespace SchoolManagementSystem2.API.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    [Route("api/[controller]")]
    [ApiController]
    public class BulkImportController : ControllerBase
    {
        private readonly IBulkImportService _bulkImportService;
        private readonly ILogger<BulkImportController> _logger;

        public BulkImportController(
            IBulkImportService bulkImportService,
            ILogger<BulkImportController> logger)
        {
            _bulkImportService = bulkImportService;
            _logger = logger;
        }

        [HttpGet("entities")]
        public IActionResult GetSupportedEntities()
        {
            var specs = _bulkImportService.GetSupportedEntities()
                .Select(s => new
                {
                    s.Key,
                    s.DisplayName,
                    s.Description,
                    s.Headers,
                    s.RequiredHeaders,
                    s.Notes
                });
            return Ok(specs);
        }

        [HttpGet("template/{entity}")]
        public IActionResult DownloadTemplate(string entity, [FromQuery] string format = "xlsx")
        {
            if (!_bulkImportService.TryParseEntity(entity, out var parsed))
            {
                return NotFound(new { Message = $"Unsupported import entity '{entity}'." });
            }

            if (string.Equals(format, "csv", StringComparison.OrdinalIgnoreCase))
            {
                var csvBytes = _bulkImportService.GenerateTemplateCsv(parsed);
                return File(csvBytes, "text/csv; charset=utf-8", $"{parsed}_Template.csv");
            }

            var xlsxBytes = _bulkImportService.GenerateTemplateExcel(parsed);
            return File(xlsxBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{parsed}_Template.xlsx");
        }

        [HttpPost("{entity}")]
        [RequestSizeLimit(BulkImportService.MaxFileSizeBytes)]
        [ProducesResponseType(typeof(BulkImportResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Import(string entity, IFormFile? file)
        {
            if (!_bulkImportService.TryParseEntity(entity, out var parsed))
            {
                return BadRequest(new { Message = $"Unsupported import entity '{entity}'." });
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest(new { Message = "Please upload a non-empty Excel (.xlsx) or CSV (.csv) file." });
            }

            int.TryParse(User.FindFirstValue("EntityId"), out int adminUserId);
            if (adminUserId <= 0) adminUserId = 1;

            _logger.LogInformation("API bulk import started by Admin {Admin} for {Entity} ({FileName}, {Size} bytes)",
                User.Identity?.Name ?? "Admin", parsed, file.FileName, file.Length);

            using var stream = file.OpenReadStream();
            var result = await _bulkImportService.ImportAsync(parsed, stream, file.FileName, adminUserId);
            return Ok(result);
        }
    }
}
