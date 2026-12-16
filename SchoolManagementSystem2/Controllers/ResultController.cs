using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Export;

namespace SchoolManagementSystem2.Controllers
{
    [Authorize]
    public class ResultController : Controller
    {
        private readonly IResultRepository _resultRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IExamRepository _examRepository;
        private readonly IClassRoomRepository _classRoomRepository;
        private readonly IClassRoomStudentRepository _classRoomStudentRepository;
        private readonly IExcelExportService _excelExportService;
        private readonly ILogger<ResultController> _logger;

        public ResultController(
            IResultRepository resultRepository,
            ISubjectRepository subjectRepository,
            IStudentRepository studentRepository,
            IExamRepository examRepository,
            IClassRoomRepository classRoomRepository,
            IClassRoomStudentRepository classRoomStudentRepository,
            IExcelExportService excelExportService,
            ILogger<ResultController> logger)
        {
            _resultRepository = resultRepository;
            _subjectRepository = subjectRepository;
            _studentRepository = studentRepository;
            _examRepository = examRepository;
            _classRoomRepository = classRoomRepository;
            _classRoomStudentRepository = classRoomStudentRepository;
            _excelExportService = excelExportService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? pageNo = 1, int? id = null, string? search = null)
        {
            ViewBag.SelectedMenu = "Result";
            ViewBag.SearchTerm = search?.Trim();
            int page = pageNo ?? id ?? 1;
            var result = await GetResultsPageAsync(page, search);
            return View(result);
        }

        [HttpGet]
        public async Task<PartialViewResult> Search(string? search = null, int pageNo = 1)
        {
            var result = await GetResultsPageAsync(pageNo, search);
            return PartialView("~/Views/Result/_ResultTable.cshtml", result);
        }

        private async Task<PagedResult<Result>> GetResultsPageAsync(int pageNo, string? search)
        {
            if (pageNo < 1) pageNo = 1;
            var trimmedSearch = search?.Trim();
            return string.IsNullOrWhiteSpace(trimmedSearch)
                ? await _resultRepository.GetResultListAsync(pageNo, ConstantHelper.PageSize)
                : await _resultRepository.GetResultListAsync(pageNo, ConstantHelper.PageSize, trimmedSearch);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Export()
        {
            var results = await _resultRepository.GetResultAsync();

            var columns = new Dictionary<string, Func<Result, object?>>
            {
                { "Student Name", r => r.StudentName },
                { "Subject Name", r => r.SubjectName ?? r.SubjcetName },
                { "Exam Type", r => r.ExamTypeDescription },
                { "Marks", r => r.Marks }
            };

            var fileBytes = _excelExportService.ExportToExcel(results, "Result", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Result.xlsx");
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? id)
        {
            ViewBag.SelectedMenu = "Result";
            var result = new Result();
            if (id.HasValue && id.Value > 0)
            {
                result = await _resultRepository.GetResultByIdAsync((int)id) ?? new Result();
            }
            result.ClassRooms = await _classRoomRepository.GetClassRoomNameAsync();
            result.Exams = await _examRepository.GetExamByTypeAsync();
            return View(result);
        }

        [HttpPost]
        public async Task<PartialViewResult> GetStudentName(int classRoomId)
        {
            var classRoomStudents = await _classRoomStudentRepository.GetClassStudentNameForResultAsync(classRoomId);
            return PartialView("~/Views/Shared/_Result.cshtml", classRoomStudents);
        }

        [HttpPost]
        public async Task<PartialViewResult> GetSubjectName(int classRoomId)
        {
            var subjectName = await _subjectRepository.GetSubjectNameByClassRoomIdAsync(classRoomId);
            return PartialView("~/Views/Shared/_ResultEntry.cshtml", subjectName);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Result result)
        {
            var isValid = await _resultRepository.InserUpdateResultAsync(result);
            if (isValid == 0)
            {
                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = "Result saved successfully.";
                return RedirectToAction(nameof(Index));
            }

            TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
            TempData["Messages"] = "This subject result has already been declared.";

            result.ClassRooms = await _classRoomRepository.GetClassRoomNameAsync();
            result.Exams = await _examRepository.GetExamByTypeAsync();
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id.HasValue && id.Value > 0)
            {
                await _resultRepository.DeleteResultAsync(id);
                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = "Result deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _resultRepository.DeleteResultAsync(id);
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = "Result deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Insert(int classRoomId, int studentId, int examId, string? subjects)
        {
            if (string.IsNullOrWhiteSpace(subjects))
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "No marks records provided.";
                return PartialView("~/Views/Shared/_MessagePartial.cshtml");
            }

            try
            {
                var subjectAndMarks = JsonConvert.DeserializeObject<List<Result>>(subjects);
                if (subjectAndMarks != null && subjectAndMarks.Count > 0)
                {
                    foreach (var item in subjectAndMarks)
                    {
                        var result = new Result
                        {
                            StudentId = studentId,
                            ClassRoomId = classRoomId,
                            ExamId = examId,
                            SubjectId = item.SubjectId,
                            Marks = item.Marks
                        };

                        await _resultRepository.InserUpdateResultAsync(result);
                    }

                    TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                    TempData["Messages"] = "Marks added successfully.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to insert results for student {StudentId}", studentId);
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "An error occurred while saving marks.";
            }

            return PartialView("~/Views/Shared/_MessagePartial.cshtml");
        }
    }
}
