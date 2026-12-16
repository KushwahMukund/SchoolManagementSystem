using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Export;

namespace SchoolManagementSystem2.Controllers
{
    [Authorize]
    public class ExamController : Controller
    {
        private readonly IExamRepository _examRepository;
        private readonly IExcelExportService _excelExportService;

        public ExamController(IExamRepository examRepository, IExcelExportService excelExportService)
        {
            _examRepository = examRepository;
            _excelExportService = excelExportService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? pageNo = 1, int? id = null, string? search = null)
        {
            ViewBag.SelectedMenu = "Exam";
            ViewBag.SearchTerm = search?.Trim();
            int page = pageNo ?? id ?? 1;
            var exams = await GetExamsPageAsync(page, search);
            return View(exams);
        }

        [HttpGet]
        public async Task<PartialViewResult> Search(string? search = null, int pageNo = 1)
        {
            var exams = await GetExamsPageAsync(pageNo, search);
            return PartialView("~/Views/Exam/_ExamTable.cshtml", exams);
        }

        private async Task<PagedResult<Exam>> GetExamsPageAsync(int pageNo, string? search)
        {
            if (pageNo < 1) pageNo = 1;
            var trimmedSearch = search?.Trim();
            return string.IsNullOrWhiteSpace(trimmedSearch)
                ? await _examRepository.GetExamDetailAsync(pageNo, ConstantHelper.PageSize)
                : await _examRepository.GetExamDetailAsync(pageNo, ConstantHelper.PageSize, trimmedSearch);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Export()
        {
            var exams = await _examRepository.GetExamByTypeAsync();

            var columns = new Dictionary<string, Func<Exam, object?>>
            {
                { "Name", e => e.Name },
                { "Exam Type", e => e.ExamTypeDescription },
                { "Date", e => e.ExamDate }
            };

            var fileBytes = _excelExportService.ExportToExcel(exams, "Exam", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Exam.xlsx");
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? id)
        {
            ViewBag.SelectedMenu = "Exam";
            var exam = id.HasValue && id.Value > 0 ? await _examRepository.GetExamByIdAsync(id.Value) : new Exam();
            return View(exam ?? new Exam());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Exam e)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.SelectedMenu = "Exam";
                return View(e);
            }

            await _examRepository.InsertUpdateExamAsync(e);
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = e.ExamId > 0 ? "Exam updated successfully." : "Exam created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id.HasValue && id.Value > 0)
            {
                await _examRepository.DeleteExamAsync(id.Value);
                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = "Exam deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _examRepository.DeleteExamAsync(id);
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = "Exam deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
