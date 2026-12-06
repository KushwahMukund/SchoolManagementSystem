using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Export;

namespace SchoolManagementSystem2.Controllers
{
    [Authorize]
    public class StudentController : Controller
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IExcelExportService _excelExportService;
        private readonly ILogger<StudentController> _logger;

        public StudentController(
            IStudentRepository studentRepository,
            IExcelExportService excelExportService,
            ILogger<StudentController> logger)
        {
            _studentRepository = studentRepository;
            _excelExportService = excelExportService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? pageNo = 1, int? id = null, string? search = null)
        {
            ViewBag.SelectedMenu = "Student";
            ViewBag.SearchTerm = search?.Trim();
            int page = pageNo ?? id ?? 1;
            var students = await GetStudentsPageAsync(page, search);
            return View(students);
        }

        [HttpGet]
        public async Task<PartialViewResult> Search(string? search = null, int pageNo = 1)
        {
            var students = await GetStudentsPageAsync(pageNo, search);
            return PartialView("~/Views/Student/_StudentTable.cshtml", students);
        }

        private async Task<PagedResult<Student>> GetStudentsPageAsync(int pageNo, string? search)
        {
            if (pageNo < 1) pageNo = 1;
            var trimmedSearch = search?.Trim();
            var students = string.IsNullOrWhiteSpace(trimmedSearch)
                ? await _studentRepository.GetStudentListAsync(pageNo, ConstantHelper.PageSize, 0)
                : await _studentRepository.GetStudentListAsync(pageNo, ConstantHelper.PageSize, 0, trimmedSearch);
            students.ControllerName = "Student";
            students.ActionName = "Index";
            return students;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Export()
        {
            var students = await _studentRepository.GetStudentNameAsync();

            var columns = new Dictionary<string, Func<Student, object?>>
            {
                { "Admission Number", s => s.AdmissionNumber },
                { "Admission Date", s => s.AdmissionDate?.ToString("dd-MM-yyyy") ?? "-" },
                { "Class", s => s.Class },
                { "Section", s => s.Section },
                { "Roll Number", s => s.RollNumber },
                { "Academic Year", s => s.AcademicYear },
                { "Name", s => s.Name },
                { "Parents", s => s.ParentName },
                { "Gender", s => s.Sex },
                { "Email", s => s.Email },
                { "Date Of Birth", s => s.DOB },
                { "Phone", s => s.Phone },
                { "Father Phone", s => s.FatherPhone },
                { "Mother Phone", s => s.MotherPhone },
                { "Guardian Name", s => s.GuardianName },
                { "Guardian Relationship", s => s.GuardianRelationship },
                { "Emergency Contact", s => s.EmergencyContact },
                { "Blood Group", s => s.BloodGroup },
                { "Previous School", s => s.PreviousSchool },
                { "Student Status", s => s.StudentStatus },
                { "Address", s => s.Address }
            };

            var fileBytes = _excelExportService.ExportToExcel(students, "Student Record", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "StudentRecord.xlsx");
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var student = await _studentRepository.GetStudentByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            return PartialView("~/Views/Student/_StudentDetailsModal.cshtml", student);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? id)
        {
            ViewBag.SelectedMenu = "Student";
            if (id.HasValue && id.Value > 0)
            {
                var student = await _studentRepository.GetStudentByIdAsync(id.Value);
                if (student == null)
                {
                    TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                    TempData["Messages"] = "Student not found.";
                    return RedirectToAction(nameof(Index));
                }
                return View(student);
            }

            return View(new Student());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            ViewBag.SelectedMenu = "Student";
            NormalizeAndValidateStudentOptions(student);

            if (!ModelState.IsValid)
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Please correct the errors in the form.";
                return View(student);
            }

            int result = await _studentRepository.InsertUpdateStudentAsync(student);
            if (result == 0)
            {
                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = student.StudentId > 0 ? "Student updated successfully." : "Student registered successfully.";
                return RedirectToAction(nameof(Index));
            }

            TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
            if (result == 2)
            {
                ModelState.AddModelError(nameof(student.AdmissionNumber), "Admission Number already exists.");
                TempData["Messages"] = "Admission Number already exists.";
            }
            else
            {
                ModelState.AddModelError(nameof(student.Email), "Email address already exists.");
                TempData["Messages"] = "Email address already exists.";
            }
            return View(student);
        }

        private void NormalizeAndValidateStudentOptions(Student student)
        {
            student.AdmissionNumber = student.AdmissionNumber?.Trim() ?? string.Empty;
            student.Class = student.Class?.Trim() ?? string.Empty;
            student.Section = student.Section?.Trim() ?? string.Empty;
            student.RollNumber = student.RollNumber?.Trim() ?? string.Empty;
            student.AcademicYear = student.AcademicYear?.Trim() ?? string.Empty;
            student.FatherPhone = student.FatherPhone?.Trim() ?? string.Empty;
            student.MotherPhone = student.MotherPhone?.Trim() ?? string.Empty;
            student.GuardianName = student.GuardianName?.Trim() ?? string.Empty;
            student.GuardianRelationship = student.GuardianRelationship?.Trim() ?? string.Empty;
            student.EmergencyContact = student.EmergencyContact?.Trim() ?? string.Empty;
            student.BloodGroup = student.BloodGroup?.Trim() ?? string.Empty;
            student.PreviousSchool = student.PreviousSchool?.Trim() ?? string.Empty;
            student.StudentStatus = student.StudentStatus?.Trim() ?? string.Empty;

            if (!string.IsNullOrEmpty(student.StudentStatus) &&
                !Student.StudentStatusOptions.Contains(student.StudentStatus, StringComparer.Ordinal))
            {
                ModelState.AddModelError(nameof(student.StudentStatus), "Please select Active, Inactive, or Transferred.");
            }

            if (!string.IsNullOrEmpty(student.BloodGroup) &&
                !Student.BloodGroupOptions.Contains(student.BloodGroup, StringComparer.Ordinal))
            {
                ModelState.AddModelError(nameof(student.BloodGroup), "Please select a valid Blood Group.");
            }
        }

        // Supports legacy GET action from view links, with audit logging
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id.HasValue && id.Value > 0)
            {
                _logger.LogInformation("Deleting student with ID {StudentId}", id.Value);
                await _studentRepository.DeleteStudentAsync(id.Value);
                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = "Student deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            _logger.LogInformation("Confirmed POST deletion for student {StudentId}", id);
            await _studentRepository.DeleteStudentAsync(id);
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = "Student deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
