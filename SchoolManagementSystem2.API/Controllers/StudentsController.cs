using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Export;

namespace SchoolManagementSystem2.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IExcelExportService? _excelExportService;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(
            IStudentRepository studentRepository,
            ILogger<StudentsController> logger,
            IExcelExportService? excelExportService = null)
        {
            _studentRepository = studentRepository;
            _logger = logger;
            _excelExportService = excelExportService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<Student>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStudents(
            [FromQuery] int pageNo = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            if (pageNo < 1) pageNo = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var trimmedSearch = search?.Trim();
            var result = string.IsNullOrWhiteSpace(trimmedSearch)
                ? await _studentRepository.GetStudentListAsync(pageNo, pageSize, 0)
                : await _studentRepository.GetStudentListAsync(pageNo, pageSize, 0, trimmedSearch);
            return Ok(result);
        }

        [HttpGet("all")]
        [ProducesResponseType(typeof(List<Student>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllStudentNames()
        {
            var students = await _studentRepository.GetStudentNameAsync() ?? new List<Student>();
            return Ok(students);
        }

        [HttpGet("options")]
        public IActionResult GetOptions()
        {
            return Ok(new
            {
                ClassSuggestions = Student.ClassSuggestions,
                SectionSuggestions = Student.SectionSuggestions,
                StatusOptions = Student.StudentStatusOptions,
                BloodGroupOptions = Student.BloodGroupOptions
            });
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Student), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetStudentById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Student ID must be greater than zero." });
            }

            var student = await _studentRepository.GetStudentByIdAsync(id);
            if (student == null || student.StudentId == 0)
            {
                return NotFound(new { Message = $"Student with ID {id} was not found." });
            }

            return Ok(student);
        }

        [HttpPost]
        [ProducesResponseType(typeof(Student), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateOrUpdateStudent([FromBody] Student student)
        {
            NormalizeAndValidateStudentOptions(student);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int duplicateCheck = await _studentRepository.InsertUpdateStudentAsync(student);
            if (duplicateCheck != 0)
            {
                var message = duplicateCheck == 2
                    ? "A student with this admission number already exists."
                    : "A student with this email address already exists.";
                return Conflict(new { Message = message });
            }

            return CreatedAtAction(nameof(GetStudentById), new { id = student.StudentId }, student);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(Student), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] Student student)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Student ID must be greater than zero." });
            }

            student.StudentId = id;
            NormalizeAndValidateStudentOptions(student);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int duplicateCheck = await _studentRepository.InsertUpdateStudentAsync(student);
            if (duplicateCheck != 0)
            {
                var message = duplicateCheck == 2
                    ? "A student with this admission number already exists."
                    : "A student with this email address already exists.";
                return Conflict(new { Message = message });
            }

            return Ok(student);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Student ID must be greater than zero." });
            }

            int rowsAffected = await _studentRepository.DeleteStudentAsync(id);
            if (rowsAffected == 0)
            {
                return NotFound(new { Message = $"Student with ID {id} was not found or could not be deleted." });
            }

            return NoContent();
        }

        [HttpGet("export")]
        public async Task<IActionResult> Export()
        {
            if (_excelExportService == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Excel export service is not configured." });
            }

            var students = await _studentRepository.GetStudentNameAsync() ?? new List<Student>();
            var columns = new Dictionary<string, Func<Student, object?>>
            {
                { "Admission No", s => s.AdmissionNumber },
                { "Name", s => s.Name },
                { "Class", s => s.Class },
                { "Section", s => s.Section },
                { "Roll Number", s => s.RollNumber },
                { "Academic Year", s => s.AcademicYear },
                { "Email", s => s.Email },
                { "Parents", s => s.ParentName },
                { "Father Phone", s => s.FatherPhone },
                { "Mother Phone", s => s.MotherPhone },
                { "Gender", s => s.Sex },
                { "DOB", s => s.DOB },
                { "Phone", s => s.Phone },
                { "Status", s => s.StudentStatus }
            };

            var fileBytes = _excelExportService.ExportToExcel(students, "Student", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Student.xlsx");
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
    }
}
