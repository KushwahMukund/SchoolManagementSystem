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
    public class SubjectsController : ControllerBase
    {
        private readonly ISubjectRepository _subjectRepository;
        private readonly IExcelExportService? _excelExportService;

        public SubjectsController(
            ISubjectRepository subjectRepository,
            IExcelExportService? excelExportService = null)
        {
            _subjectRepository = subjectRepository;
            _excelExportService = excelExportService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<Subject>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSubjects(
            [FromQuery] int pageNo = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            if (pageNo < 1) pageNo = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var trimmed = search?.Trim();
            var result = string.IsNullOrWhiteSpace(trimmed)
                ? await _subjectRepository.GetSubjectListAsync(pageNo, pageSize)
                : await _subjectRepository.GetSubjectListAsync(pageNo, pageSize, trimmed);

            return Ok(result);
        }

        [HttpGet("all")]
        [ProducesResponseType(typeof(List<Subject>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllSubjects()
        {
            var subjects = await _subjectRepository.GetSubjectByNameAsync() ?? new List<Subject>();
            return Ok(subjects);
        }

        [HttpGet("by-classroom/{classRoomId:int}")]
        [ProducesResponseType(typeof(List<Subject>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSubjectsByClassRoom(int classRoomId)
        {
            if (classRoomId <= 0)
            {
                return BadRequest(new { Message = "ClassRoom ID must be greater than zero." });
            }

            var subjects = await _subjectRepository.GetSubjectNameByClassRoomIdAsync(classRoomId) ?? new List<Subject>();
            return Ok(subjects);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Subject), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSubjectById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Subject ID must be greater than zero." });
            }

            var subject = await _subjectRepository.GetSubjectByIdAsync(id);
            if (subject == null || subject.SubjectId == 0)
            {
                return NotFound(new { Message = $"Subject with ID {id} was not found." });
            }

            return Ok(subject);
        }

        [HttpPost]
        [ProducesResponseType(typeof(Subject), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateSubject([FromBody] Subject subject)
        {
            ValidateSubject(subject);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int saveResult = await _subjectRepository.InsertUpdateSubjectAsync(subject);
            if (saveResult == -1)
            {
                return BadRequest(new { Message = "Subject Code cannot be null or empty." });
            }
            if (saveResult == -2)
            {
                return Conflict(new { Message = "Subject Code already exists." });
            }

            return CreatedAtAction(nameof(GetSubjectById), new { id = subject.SubjectId }, subject);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(Subject), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateSubject(int id, [FromBody] Subject subject)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Subject ID must be greater than zero." });
            }

            subject.SubjectId = id;
            ValidateSubject(subject);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int saveResult = await _subjectRepository.InsertUpdateSubjectAsync(subject);
            if (saveResult == -1)
            {
                return BadRequest(new { Message = "Subject Code cannot be null or empty." });
            }
            if (saveResult == -2)
            {
                return Conflict(new { Message = "Subject Code already exists." });
            }

            return Ok(subject);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Subject ID must be greater than zero." });
            }

            int rowsAffected = await _subjectRepository.DeleteSubjectAsync(id);
            if (rowsAffected == 0)
            {
                return NotFound(new { Message = $"Subject with ID {id} was not found." });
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

            var subjects = await _subjectRepository.GetSubjectByNameAsync() ?? new List<Subject>();
            var columns = new Dictionary<string, Func<Subject, object?>>
            {
                { "Subject Code", s => s.SubjectCode },
                { "Subject Name", s => s.Name },
                { "Grade", s => s.Grade },
                { "Subject Type", s => s.SubjectType },
                { "Status", s => s.Status },
                { "Description", s => s.Description }
            };

            var fileBytes = _excelExportService.ExportToExcel(subjects, "Subject", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Subject.xlsx");
        }

        private void ValidateSubject(Subject s)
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
        }
    }
}
