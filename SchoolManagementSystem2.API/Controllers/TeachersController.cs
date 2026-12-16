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
    public class TeachersController : ControllerBase
    {
        private readonly ITeacherRepository _teacherRepository;
        private readonly IExcelExportService? _excelExportService;

        public TeachersController(
            ITeacherRepository teacherRepository,
            IExcelExportService? excelExportService = null)
        {
            _teacherRepository = teacherRepository;
            _excelExportService = excelExportService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<Teacher>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTeachers(
            [FromQuery] int pageNo = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            if (pageNo < 1) pageNo = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var trimmed = search?.Trim();
            var result = string.IsNullOrWhiteSpace(trimmed)
                ? await _teacherRepository.GetTeacherListAsync(pageNo, pageSize)
                : await _teacherRepository.GetTeacherListAsync(pageNo, pageSize, trimmed);

            return Ok(result);
        }

        [HttpGet("all")]
        [ProducesResponseType(typeof(List<Teacher>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllTeachers()
        {
            var teachers = await _teacherRepository.GetTeachersAsync() ?? new List<Teacher>();
            return Ok(teachers);
        }

        [HttpGet("options")]
        public IActionResult GetOptions()
        {
            return Ok(new
            {
                GenderOptions = Teacher.GenderOptions,
                DesignationOptions = Teacher.DesignationOptions,
                EmploymentTypeOptions = Teacher.EmploymentTypeOptions,
                StatusOptions = Teacher.StatusOptions,
                BloodGroupOptions = Teacher.BloodGroupOptions
            });
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Teacher), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTeacherById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Teacher ID must be greater than zero." });
            }

            var teacher = await _teacherRepository.GetTeacherByIdAsync(id);
            if (teacher == null || teacher.TeacherId == 0)
            {
                return NotFound(new { Message = $"Teacher with ID {id} was not found." });
            }

            return Ok(teacher);
        }

        [HttpPost]
        [ProducesResponseType(typeof(Teacher), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateTeacher([FromBody] Teacher teacher)
        {
            NormalizeAndValidateTeacherOptions(teacher);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int result = await _teacherRepository.InsertUpdateTeacherAsync(teacher);
            if (result != 0)
            {
                var message = result == 2
                    ? "Employee ID already exists."
                    : "Email address already exists.";
                return Conflict(new { Message = message });
            }

            return CreatedAtAction(nameof(GetTeacherById), new { id = teacher.TeacherId }, teacher);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(Teacher), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateTeacher(int id, [FromBody] Teacher teacher)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Teacher ID must be greater than zero." });
            }

            teacher.TeacherId = id;
            NormalizeAndValidateTeacherOptions(teacher);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int result = await _teacherRepository.InsertUpdateTeacherAsync(teacher);
            if (result != 0)
            {
                var message = result == 2
                    ? "Employee ID already exists."
                    : "Email address already exists.";
                return Conflict(new { Message = message });
            }

            return Ok(teacher);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteTeacher(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Teacher ID must be greater than zero." });
            }

            int rowsAffected = await _teacherRepository.DeleteTeacherAsync(id);
            if (rowsAffected == 0)
            {
                return NotFound(new { Message = $"Teacher with ID {id} was not found." });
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

            var teachers = await _teacherRepository.GetTeachersAsync() ?? new List<Teacher>();
            var columns = new Dictionary<string, Func<Teacher, object?>>
            {
                { "Employee ID", t => t.EmployeeId },
                { "Name", t => t.Name },
                { "Email", t => t.Email },
                { "Gender", t => t.Sex },
                { "Designation", t => t.Designation },
                { "Subject", t => t.Specialization },
                { "Qualification", t => t.Qualification },
                { "Employment Type", t => t.EmploymentType },
                { "Status", t => t.Status },
                { "Phone", t => t.Phone },
                { "DOB", t => t.DOB }
            };

            var fileBytes = _excelExportService.ExportToExcel(teachers, "Teacher", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Teacher.xlsx");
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
    }
}
