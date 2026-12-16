using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Export;

namespace SchoolManagementSystem2.Controllers
{
    [Authorize]
    public class IssueController : Controller
    {
        private readonly IIssueRepository _issueRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IExcelExportService _excelExportService;

        public IssueController(
            IIssueRepository issueRepository,
            IStudentRepository studentRepository,
            IExcelExportService excelExportService)
        {
            _issueRepository = issueRepository;
            _studentRepository = studentRepository;
            _excelExportService = excelExportService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? pageNo = 1, int? id = null, string? search = null)
        {
            ViewBag.SelectedMenu = "Issue";
            ViewBag.SearchTerm = search?.Trim();
            int page = pageNo ?? id ?? 1;
            var list = await GetIssuesPageAsync(page, search);
            return View(list);
        }

        [HttpGet]
        public async Task<PartialViewResult> Search(string? search = null, int pageNo = 1)
        {
            var list = await GetIssuesPageAsync(pageNo, search);
            return PartialView("~/Views/Issue/_IssueTable.cshtml", list);
        }

        private async Task<PagedResult<Issue>> GetIssuesPageAsync(int pageNo, string? search)
        {
            if (pageNo < 1) pageNo = 1;
            var trimmedSearch = search?.Trim();
            return string.IsNullOrWhiteSpace(trimmedSearch)
                ? await _issueRepository.GetIssueListAsync(pageNo, ConstantHelper.PageSize)
                : await _issueRepository.GetIssueListAsync(pageNo, ConstantHelper.PageSize, trimmedSearch);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Export()
        {
            var issues = await _issueRepository.GetIssueAsync();

            var columns = new Dictionary<string, Func<Issue, object?>>
            {
                { "Student Name", i => i.Name },
                { "Issue Type", i => i.Type },
                { "Is Resolved", i => i.IsResolved ? "Yes" : "No" }
            };

            var fileBytes = _excelExportService.ExportToExcel(issues, "Issue", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Issue.xlsx");
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? id)
        {
            ViewBag.SelectedMenu = "Issue";
            var issue = new Issue();
            if (id.HasValue && id.Value > 0)
            {
                issue = await _issueRepository.GetIssueByIdAsync(id.Value) ?? new Issue();
            }
            issue.Students = await _studentRepository.GetStudentNameAsync();
            return View(issue);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Issue issue)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.SelectedMenu = "Issue";
                issue.Students = await _studentRepository.GetStudentNameAsync();
                return View(issue);
            }

            await _issueRepository.InsertUpdateIssueAsync(issue);
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = issue.IssueId > 0 ? "Issue updated successfully." : "Issue reported successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id.HasValue && id.Value > 0)
            {
                await _issueRepository.DeleteIssueAsync(id.Value);
                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = "Issue deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _issueRepository.DeleteIssueAsync(id);
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = "Issue deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
