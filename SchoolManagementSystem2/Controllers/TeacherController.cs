using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Services.Export;
using SchoolManagementSystem2.Repository;

namespace SchoolManagementSystem2.Controllers
{
    [Authorize]
    public class TeacherController : Controller
    {
        private readonly ITeacherRepository _teacherRepository;
        private readonly ISubjectRepository? _subjectRepository;
        private readonly IExcelExportService _excelExportService;
        private readonly ILogger<TeacherController> _logger;

        public TeacherController(
            ITeacherRepository teacherRepository,
            IExcelExportService excelExportService,
            ILogger<TeacherController> logger,
            ISubjectRepository? subjectRepository = null)
        {
            _teacherRepository = teacherRepository;
            _excelExportService = excelExportService;
            _logger = logger;
            _subjectRepository = subjectRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? pageNo = 1, int? id = null, string? search = null)
        {
            ViewBag.SelectedMenu = "Teacher";
            ViewBag.SearchTerm = search?.Trim();
            int page = pageNo ?? id ?? 1;
            var teachers = await GetTeachersPageAsync(page, search);
            return View(teachers);
        }

        [HttpGet]
        public async Task<PartialViewResult> Search(string? search = null, int pageNo = 1)
        {
            var teachers = await GetTeachersPageAsync(pageNo, search);
            return PartialView("~/Views/Teacher/_TeacherTable.cshtml", teachers);
        }

        private async Task<PagedResult<Teacher>> GetTeachersPageAsync(int pageNo, string? search)
        {
            if (pageNo < 1) pageNo = 1;
            var trimmedSearch = search?.Trim();
            var teachers = string.IsNullOrWhiteSpace(trimmedSearch)
                ? await _teacherRepository.GetTeacherListAsync(pageNo, ConstantHelper.PageSize)
                : await _teacherRepository.GetTeacherListAsync(pageNo, ConstantHelper.PageSize, trimmedSearch);
            teachers.ControllerName = "Teacher";
            teachers.ActionName = "Index";
            return teachers;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Export()
        {
            var teachers = await _teacherRepository.GetTeachersAsync();

            var columns = new Dictionary<string, Func<Teacher, object?>>
            {
                { "Employee ID", t => t.EmployeeId },
                { "Name", t => t.Name },
                { "Email", t => t.Email },
                { "Gender", t => t.Sex },
                { "Date Of Birth", t => t.DOB },
                { "Phone", t => t.Phone },
                { "Address", t => t.Address },
                { "Designation", t => t.Designation },
                { "Specialization", t => t.Specialization },
                { "Qualification", t => t.Qualification },
                { "Employment Type", t => t.EmploymentType },
                { "Status", t => t.Status },
                { "Emergency Contact", t => t.EmergencyContact },
                { "Blood Group", t => t.BloodGroup },
                { "Date Of Joining", t => t.DateOfJoining.ToString("dd-MM-yyyy") }
            };

            var fileBytes = _excelExportService.ExportToExcel(teachers, "Teacher", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Teacher.xlsx");
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var teacher = await _teacherRepository.GetTeacherByIdAsync(id);
            if (teacher == null)
            {
                return NotFound();
            }

            return PartialView("~/Views/Teacher/_TeacherDetailsModal.cshtml", teacher);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? id)
        {
            ViewBag.SelectedMenu = "Teacher";
            if (id.HasValue && id.Value > 0)
            {
                var teacher = await _teacherRepository.GetTeacherByIdAsync(id.Value);
                if (teacher == null)
                {
                    TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                    TempData["Messages"] = "Teacher not found.";
                    return RedirectToAction(nameof(Index));
                }

                await PopulateSubjectsAsync(teacher);
                return View(teacher);
            }

            var newTeacher = new Teacher();
            await PopulateSubjectsAsync(newTeacher);
            return View(newTeacher);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Teacher teacher)
        {
            ViewBag.SelectedMenu = "Teacher";
            NormalizeAndValidateTeacherOptions(teacher);

            if (!ModelState.IsValid)
            {
                await PopulateSubjectsAsync(teacher);
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Please correct the form validation errors.";
                return View(teacher);
            }

            int isValid = await _teacherRepository.InsertUpdateTeacherAsync(teacher);
            if (isValid == 0)
            {
                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = teacher.TeacherId > 0 ? "Teacher updated successfully." : "Teacher registered successfully.";
                return RedirectToAction(nameof(Index));
            }

            await PopulateSubjectsAsync(teacher);
            TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
            if (isValid == 2)
            {
                ModelState.AddModelError(nameof(teacher.EmployeeId), "Employee ID already exists.");
                TempData["Messages"] = "Employee ID already exists.";
            }
            else
            {
                ModelState.AddModelError(nameof(teacher.Email), "Email address already exists.");
                TempData["Messages"] = "Email address already exists.";
            }
            return View(teacher);
        }

        private async Task PopulateSubjectsAsync(Teacher teacher)
        {
            teacher.Subjects = _subjectRepository != null
                ? (await _subjectRepository.GetSubjectByNameAsync()) ?? new List<Subject>()
                : new List<Subject>();
        }

        private void NormalizeAndValidateTeacherOptions(Teacher teacher)
        {
            teacher.EmployeeId = teacher.EmployeeId?.Trim() ?? string.Empty;
            teacher.Sex = teacher.Sex?.Trim() ?? string.Empty;
            teacher.Designation = teacher.Designation?.Trim() ?? string.Empty;
            teacher.Specialization = teacher.Specialization?.Trim() ?? string.Empty;
            teacher.Qualification = teacher.Qualification?.Trim() ?? string.Empty;
            teacher.EmploymentType = teacher.EmploymentType?.Trim() ?? string.Empty;
            teacher.Status = teacher.Status?.Trim() ?? string.Empty;
            teacher.EmergencyContact = teacher.EmergencyContact?.Trim() ?? string.Empty;
            teacher.BloodGroup = teacher.BloodGroup?.Trim() ?? string.Empty;

            if (!string.IsNullOrEmpty(teacher.Sex) &&
                !Teacher.GenderOptions.Contains(teacher.Sex, StringComparer.Ordinal))
            {
                ModelState.AddModelError(nameof(teacher.Sex), "Please select Male or Female.");
            }

            if (!string.IsNullOrEmpty(teacher.Designation) &&
                !Teacher.DesignationOptions.Contains(teacher.Designation, StringComparer.Ordinal))
            {
                ModelState.AddModelError(nameof(teacher.Designation), "Please select a valid Designation.");
            }

            if (!string.IsNullOrEmpty(teacher.EmploymentType) &&
                !Teacher.EmploymentTypeOptions.Contains(teacher.EmploymentType, StringComparer.Ordinal))
            {
                ModelState.AddModelError(nameof(teacher.EmploymentType), "Please select Full-Time, Part-Time, or Contract.");
            }

            if (!string.IsNullOrEmpty(teacher.Status) &&
                !Teacher.StatusOptions.Contains(teacher.Status, StringComparer.Ordinal))
            {
                ModelState.AddModelError(nameof(teacher.Status), "Please select Active, Inactive, or On Leave.");
            }

            if (!string.IsNullOrEmpty(teacher.BloodGroup) &&
                !Teacher.BloodGroupOptions.Contains(teacher.BloodGroup, StringComparer.Ordinal))
            {
                ModelState.AddModelError(nameof(teacher.BloodGroup), "Please select a valid Blood Group.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id.HasValue && id.Value > 0)
            {
                _logger.LogInformation("Deleting teacher {TeacherId}", id.Value);
                await _teacherRepository.DeleteTeacherAsync(id.Value);
                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = "Teacher deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            _logger.LogInformation("Confirmed POST deletion for teacher {TeacherId}", id);
            await _teacherRepository.DeleteTeacherAsync(id);
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = "Teacher deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
