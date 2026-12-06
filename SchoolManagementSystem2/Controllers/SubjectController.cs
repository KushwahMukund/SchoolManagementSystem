using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Export;

namespace SchoolManagementSystem2.Controllers
{
    [Authorize]
    public class SubjectController : Controller
    { 
        private readonly ISubjectRepository _subjectRepository;
        private readonly IExcelExportService _excelExportService;

        public SubjectController(ISubjectRepository subjectRepository, IExcelExportService excelExportService)
        {
            _subjectRepository = subjectRepository;
            _excelExportService = excelExportService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? pageNo = 1, int? id = null, string? search = null)
        {
            ViewBag.SelectedMenu = "Subject";
            ViewBag.SearchTerm = search?.Trim();
            int page = pageNo ?? id ?? 1;
            var subjects = await GetSubjectsPageAsync(page, search);
            return View(subjects);
        }

        [HttpGet]
        public async Task<PartialViewResult> Search(string? search = null, int pageNo = 1)
        {
            var subjects = await GetSubjectsPageAsync(pageNo, search);
            return PartialView("~/Views/Subject/_SubjectTable.cshtml", subjects);
        }

        private async Task<PagedResult<Subject>> GetSubjectsPageAsync(int pageNo, string? search)
        {
            if (pageNo < 1) pageNo = 1;
            var trimmedSearch = search?.Trim();
            return string.IsNullOrWhiteSpace(trimmedSearch)
                ? await _subjectRepository.GetSubjectListAsync(pageNo, ConstantHelper.PageSize)
                : await _subjectRepository.GetSubjectListAsync(pageNo, ConstantHelper.PageSize, trimmedSearch);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Export()
        {
            var subjects = await _subjectRepository.GetSubjectByNameAsync();

            var columns = new Dictionary<string, Func<Subject, object?>>
            {
                { "Subject Code", s => s.SubjectCode },
                { "Name", s => s.Name },
                { "Grade", s => s.Grade },
                { "Subject Type", s => s.SubjectType },
                { "Status", s => s.Status },
                { "Description", s => s.Description }
            };

            var fileBytes = _excelExportService.ExportToExcel(subjects, "Subject", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Subject.xlsx");
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? id)
        {
            ViewBag.SelectedMenu = "Subject";
            if (id.HasValue && id.Value > 0)
            {
                var s = await _subjectRepository.GetSubjectByIdAsync(id.Value);
                if (s == null)
                {
                    TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                    TempData["Messages"] = "Subject not found.";
                    return RedirectToAction(nameof(Index));
                }
                return View(s); 
            }
            return View(new Subject());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Subject s)
        {
            s.SubjectCode = s.SubjectCode?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(s.SubjectCode))
            {
                ModelState.AddModelError(nameof(s.SubjectCode), "Subject Code is required.");
            }

            if (s.SubjectType != "Core" && s.SubjectType != "Optional")
            {
                ModelState.AddModelError(nameof(s.SubjectType), "Please select Core or Optional.");
            }

            if (s.Status != "Active" && s.Status != "Inactive")
            {
                ModelState.AddModelError(nameof(s.Status), "Please select Active or Inactive.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.SelectedMenu = "Subject";
                return View(s);
            }

            var saveResult = await _subjectRepository.InsertUpdateSubjectAsync(s);
            if (saveResult == -1)
            {
                ViewBag.SelectedMenu = "Subject";
                ModelState.AddModelError(nameof(s.SubjectCode), "Subject Code cannot be null or empty.");
                return View(s);
            }

            if (saveResult == -2)
            {
                ViewBag.SelectedMenu = "Subject";
                ModelState.AddModelError(nameof(s.SubjectCode), "Subject Code already exists.");
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Subject Code already exists.";
                return View(s);
            }

            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = s.SubjectId > 0 ? "Subject updated successfully." : "Subject created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id.HasValue && id.Value > 0)
            {
                await _subjectRepository.DeleteSubjectAsync(id.Value);
                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = "Subject deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _subjectRepository.DeleteSubjectAsync(id);
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = "Subject deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
