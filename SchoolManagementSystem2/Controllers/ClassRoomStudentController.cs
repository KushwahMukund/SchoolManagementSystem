using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Export;

namespace SchoolManagementSystem2.Controllers
{
    [Authorize]
    public class ClassRoomStudentController : Controller
    {
        private readonly IClassRoomStudentRepository _classRoomStudentRepository;
        private readonly IClassRoomRepository _classRoomRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IExcelExportService _excelExportService;

        public ClassRoomStudentController(
            IClassRoomStudentRepository classRoomStudentRepository,
            IClassRoomRepository classRoomRepository,
            IStudentRepository studentRepository,
            IExcelExportService excelExportService)
        {
            _classRoomStudentRepository = classRoomStudentRepository;
            _classRoomRepository = classRoomRepository;
            _studentRepository = studentRepository;
            _excelExportService = excelExportService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? pageNo = 1, int? id = null, string? search = null)
        {
            ViewBag.SelectedMenu = "ClassRoomStudent";
            ViewBag.SearchTerm = search?.Trim();
            int page = pageNo ?? id ?? 1;
            var crs = await GetClassRoomStudentsPageAsync(page, search);
            return View(crs);
        }

        [HttpGet]
        public async Task<PartialViewResult> Search(string? search = null, int pageNo = 1)
        {
            var crs = await GetClassRoomStudentsPageAsync(pageNo, search);
            return PartialView("~/Views/ClassRoomStudent/_ClassRoomStudentTable.cshtml", crs);
        }

        private async Task<PagedResult<ClassRoomStudent>> GetClassRoomStudentsPageAsync(int pageNo, string? search)
        {
            if (pageNo < 1) pageNo = 1;
            var trimmedSearch = search?.Trim();
            return string.IsNullOrWhiteSpace(trimmedSearch)
                ? await _classRoomStudentRepository.GetClassRoomStudentListAsync(pageNo, ConstantHelper.PageSize)
                : await _classRoomStudentRepository.GetClassRoomStudentListAsync(pageNo, ConstantHelper.PageSize, trimmedSearch);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Export()
        {
            var classRoomStudents = await _classRoomStudentRepository.GetClassRoomStudentAsync();

            var columns = new Dictionary<string, Func<ClassRoomStudent, object?>>
            {
                { "Student", c => c.Name },
                { "Grade", c => c.Grade },
                { "Section", c => c.Section }
            };

            var fileBytes = _excelExportService.ExportToExcel(classRoomStudents, "ClassStudent", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ClassStudent.xlsx");
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? id)
        {
            ViewBag.SelectedMenu = "ClassRoomStudent";
            var classRoomStudent = new ClassRoomStudent();
            if (id.HasValue && id.Value > 0)
            {
                classRoomStudent = await _classRoomStudentRepository.GetClassRoomStudentByIdAsync(id.Value) ?? new ClassRoomStudent();
            }
            classRoomStudent.ClassRooms = await _classRoomRepository.GetClassRoomNameAsync();
            classRoomStudent.Students = await _studentRepository.GetStudentNameAsync();
            return View(classRoomStudent);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClassRoomStudent crs)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.SelectedMenu = "ClassRoomStudent";
                crs.ClassRooms = await _classRoomRepository.GetClassRoomNameAsync();
                crs.Students = await _studentRepository.GetStudentNameAsync();
                return View(crs);
            }

            await _classRoomStudentRepository.InsertUpdateClassRoomStudentAsync(crs);
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = crs.ClassRoomStudentId > 0 ? "Classroom student updated." : "Classroom student assigned.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id.HasValue && id.Value > 0)
            {
                await _classRoomStudentRepository.DeleteClassRoomStudentAsync(id.Value);
                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = "Record deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _classRoomStudentRepository.DeleteClassRoomStudentAsync(id);
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = "Record deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
