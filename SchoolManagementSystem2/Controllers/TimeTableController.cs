using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Export;

namespace SchoolManagementSystem2.Controllers
{
    [Authorize]
    public class TimeTableController : Controller
    {
        private readonly ITimeTableRepository _timeTableRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly ITeacherRepository _teacherRepository;
        private readonly IExcelExportService _excelExportService;

        public TimeTableController(
            ITimeTableRepository timeTableRepository,
            ISubjectRepository subjectRepository,
            ITeacherRepository teacherRepository,
            IExcelExportService excelExportService)
        {
            _timeTableRepository = timeTableRepository;
            _subjectRepository = subjectRepository;
            _teacherRepository = teacherRepository;
            _excelExportService = excelExportService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? pageNo = 1, int? id = null, string? search = null)
        {
            ViewBag.SelectedMenu = "TimeTable";
            ViewBag.SearchTerm = search?.Trim();
            int page = pageNo ?? id ?? 1;
            var list = await GetTimeTablesPageAsync(page, search);
            return View(list);
        }

        [HttpGet]
        public async Task<PartialViewResult> Search(string? search = null, int pageNo = 1)
        {
            var list = await GetTimeTablesPageAsync(pageNo, search);
            return PartialView("~/Views/TimeTable/_TimeTableTable.cshtml", list);
        }

        private async Task<PagedResult<TimeTable>> GetTimeTablesPageAsync(int pageNo, string? search)
        {
            if (pageNo < 1) pageNo = 1;
            var trimmedSearch = search?.Trim();
            return string.IsNullOrWhiteSpace(trimmedSearch)
                ? await _timeTableRepository.GetTimeTableListAsync(pageNo, ConstantHelper.PageSize)
                : await _timeTableRepository.GetTimeTableListAsync(pageNo, ConstantHelper.PageSize, trimmedSearch);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Export()
        {
            var timeTables = await _timeTableRepository.GetTimeTableAsync();

            var columns = new Dictionary<string, Func<TimeTable, object?>>
            {
                { "Day", t => t.Day },
                { "Subject", t => t.SubjectName },
                { "Teacher", t => t.TeacherName },
                { "Time", t => t.Time }
            };

            var fileBytes = _excelExportService.ExportToExcel(timeTables, "Time Table", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "TimeTable.xlsx");
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? id)
        {
            ViewBag.SelectedMenu = "TimeTable";
            var timeTable = new TimeTable();
            if (id.HasValue && id.Value > 0)
            {
                timeTable = await _timeTableRepository.GetTimeTableByIdAsync(id.Value) ?? new TimeTable();
            }

            timeTable.Subjects = await _subjectRepository.GetSubjectByNameAsync();
            timeTable.Teachers = await _teacherRepository.GetTeachersAsync();
            return View(timeTable);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TimeTable tt)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.SelectedMenu = "TimeTable";
                tt.Subjects = await _subjectRepository.GetSubjectByNameAsync();
                tt.Teachers = await _teacherRepository.GetTeachersAsync();
                return View(tt);
            }

            await _timeTableRepository.InsertupdateTimeTableAsync(tt);
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = tt.TimeTableId > 0 ? "Time Table updated successfully." : "Time Table created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id.HasValue && id.Value > 0)
            {
                await _timeTableRepository.DeleteTimeTableByIdAsync(id.Value);
                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = "Time Table deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _timeTableRepository.DeleteTimeTableByIdAsync(id);
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = "Time Table deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
