using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Export;

namespace SchoolManagementSystem2.Controllers
{
    [Authorize]
    public class ClassRoomController : Controller
    {
        private readonly IClassRoomRepository _classRoomRepository;
        private readonly ITeacherRepository _teacherRepository;
        private readonly IExcelExportService _excelExportService;

        public ClassRoomController(
            IClassRoomRepository classRoomRepository,
            ITeacherRepository teacherRepository,
            IExcelExportService excelExportService)
        {
            _classRoomRepository = classRoomRepository;
            _teacherRepository = teacherRepository;
            _excelExportService = excelExportService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? pageNo = 1, int? id = null, string? search = null)
        {
            ViewBag.SelectedMenu = "ClassRoom";
            ViewBag.SearchTerm = search?.Trim();
            int page = pageNo ?? id ?? 1;
            var list = await GetClassRoomsPageAsync(page, search);
            return View(list);
        }

        [HttpGet]
        public async Task<PartialViewResult> Search(string? search = null, int pageNo = 1)
        {
            var list = await GetClassRoomsPageAsync(pageNo, search);
            return PartialView("~/Views/ClassRoom/_ClassRoomTable.cshtml", list);
        }

        private async Task<PagedResult<ClassRoom>> GetClassRoomsPageAsync(int pageNo, string? search)
        {
            if (pageNo < 1) pageNo = 1;
            var trimmedSearch = search?.Trim();
            return string.IsNullOrWhiteSpace(trimmedSearch)
                ? await _classRoomRepository.GetClassroomListAsync(pageNo, ConstantHelper.PageSize)
                : await _classRoomRepository.GetClassroomListAsync(pageNo, ConstantHelper.PageSize, trimmedSearch);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Export()
        {
            var classRooms = await _classRoomRepository.GetClassRoomNameAsync();

            var columns = new Dictionary<string, Func<ClassRoom, object?>>
            {
                { "Section", c => c.Section },
                { "Grade", c => c.Grade },
                { "Teacher", c => c.Name }
            };

            var fileBytes = _excelExportService.ExportToExcel(classRooms, "Class", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Class.xlsx");
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? id)
        {
            ViewBag.SelectedMenu = "ClassRoom";
            var classRoom = new ClassRoom();
            if (id.HasValue && id.Value > 0)
            {
                classRoom = await _classRoomRepository.GetClassRoomByIdAsync(id.Value) ?? new ClassRoom();
            }
            classRoom.Teachers = await _teacherRepository.GetTeachersAsync();
            return View(classRoom);  
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClassRoom cr)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.SelectedMenu = "ClassRoom";
                cr.Teachers = await _teacherRepository.GetTeachersAsync();
                return View(cr);
            }

            await _classRoomRepository.InsertUpdateClassRoomAsync(cr);
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = cr.ClassRoomId > 0 ? "Classroom updated successfully." : "Classroom created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id.HasValue && id.Value > 0)
            {
                await _classRoomRepository.DeleteClassRoomAsync(id.Value);
                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = "Classroom deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _classRoomRepository.DeleteClassRoomAsync(id);
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = "Classroom deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
