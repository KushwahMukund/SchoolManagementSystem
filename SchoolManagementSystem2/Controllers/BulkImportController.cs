using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Services.Import;
using System.Security.Claims;

namespace SchoolManagementSystem2.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class BulkImportController : Controller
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

        [HttpGet]
        public IActionResult Index(string? entity = null)
        {
            ViewBag.SelectedMenu = "BulkImport";
            var entities = _bulkImportService.GetSupportedEntities();
            var selected = _bulkImportService.TryParseEntity(entity, out var parsed)
                ? parsed
                : BulkImportEntity.Teacher;

            ViewBag.Entities = entities;
            ViewBag.SelectedEntity = selected;
            ViewBag.SelectedSpec = _bulkImportService.GetTemplateSpec(selected);
            return View(model: null);
        }

        [HttpGet]
        public IActionResult DownloadTemplate(string entity, string format = "xlsx")
        {
            if (!_bulkImportService.TryParseEntity(entity, out var parsed))
            {
                return NotFound("Unsupported import entity.");
            }

            if (string.Equals(format, "csv", StringComparison.OrdinalIgnoreCase))
            {
                var csvBytes = _bulkImportService.GenerateTemplateCsv(parsed);
                return File(csvBytes, "text/csv; charset=utf-8", $"{parsed}_Template.csv");
            }

            var xlsxBytes = _bulkImportService.GenerateTemplateExcel(parsed);
            return File(xlsxBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{parsed}_Template.xlsx");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(string entity, IFormFile? file)
        {
            ViewBag.SelectedMenu = "BulkImport";
            var entities = _bulkImportService.GetSupportedEntities();
            var selected = _bulkImportService.TryParseEntity(entity, out var parsed)
                ? parsed
                : BulkImportEntity.Teacher;

            ViewBag.Entities = entities;
            ViewBag.SelectedEntity = selected;
            ViewBag.SelectedSpec = _bulkImportService.GetTemplateSpec(selected);

            if (!_bulkImportService.TryParseEntity(entity, out parsed))
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Please select a valid import module.";
                return View("Index", model: null);
            }

            if (file == null || file.Length == 0)
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Please choose an Excel (.xlsx) or CSV (.csv) file to upload.";
                return View("Index", model: null);
            }

            int.TryParse(User.FindFirstValue("EntityId"), out int adminUserId);
            if (adminUserId <= 0) adminUserId = 1;

            _logger.LogInformation("Admin {AdminName} started bulk import for {Entity} from {FileName} ({Size} bytes)",
                User.Identity?.Name ?? "Admin", parsed, file.FileName, file.Length);

            using var stream = file.OpenReadStream();
            var result = await _bulkImportService.ImportAsync(parsed, stream, file.FileName, adminUserId);

            if (result.InsertedCount > 0 && result.FailedCount == 0 && result.SkippedCount == 0)
            {
                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = $"Successfully imported {result.InsertedCount} {parsed} record(s).";
            }
            else if (result.InsertedCount > 0)
            {
                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = $"Imported {result.InsertedCount}, skipped {result.SkippedCount}, failed {result.FailedCount} out of {result.TotalRows} row(s).";
            }
            else
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = $"No records imported. Skipped: {result.SkippedCount}, Failed: {result.FailedCount}.";
            }

            return View("Index", result);
        }
    }
}
