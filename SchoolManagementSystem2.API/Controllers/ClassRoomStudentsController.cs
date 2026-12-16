using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.API.Models;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Export;

namespace SchoolManagementSystem2.API.Controllers
{
    [Authorize]
    [Route("api/classroom-students")]
    [ApiController]
    public class ClassRoomStudentsController : ControllerBase
    {
        private readonly IClassRoomStudentRepository _classRoomStudentRepository;
        private readonly IExcelExportService? _excelExportService;

        public ClassRoomStudentsController(
            IClassRoomStudentRepository classRoomStudentRepository,
            IExcelExportService? excelExportService = null)
        {
            _classRoomStudentRepository = classRoomStudentRepository;
            _excelExportService = excelExportService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<ClassRoomStudent>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetClassRoomStudents(
            [FromQuery] int pageNo = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            if (pageNo < 1) pageNo = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var trimmed = search?.Trim();
            var result = string.IsNullOrWhiteSpace(trimmed)
                ? await _classRoomStudentRepository.GetClassRoomStudentListAsync(pageNo, pageSize)
                : await _classRoomStudentRepository.GetClassRoomStudentListAsync(pageNo, pageSize, trimmed);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ClassRoomStudent), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "ID must be greater than zero." });
            }

            var item = await _classRoomStudentRepository.GetClassRoomStudentByIdAsync(id);
            if (item == null || item.ClassRoomStudentId == 0)
            {
                return NotFound(new { Message = $"ClassRoomStudent with ID {id} was not found." });
            }

            return Ok(item);
        }

        [HttpGet("by-classroom/{classRoomId:int}/attendance")]
        [ProducesResponseType(typeof(List<Student>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStudentsForAttendance(int classRoomId)
        {
            if (classRoomId <= 0)
            {
                return BadRequest(new { Message = "ClassRoom ID must be greater than zero." });
            }

            var students = await _classRoomStudentRepository.GetClassStudentNameAttendenceAsync(classRoomId) ?? new List<Student>();
            return Ok(students);
        }

        [HttpGet("by-classroom/{classRoomId:int}/results")]
        [ProducesResponseType(typeof(List<Student>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStudentsForResults(int classRoomId)
        {
            if (classRoomId <= 0)
            {
                return BadRequest(new { Message = "ClassRoom ID must be greater than zero." });
            }

            var students = await _classRoomStudentRepository.GetClassStudentNameForResultAsync(classRoomId) ?? new List<Student>();
            return Ok(students);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ClassRoomStudent), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AssignStudents([FromBody] ClassRoomStudentRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var model = new ClassRoomStudent
            {
                ClassRoomId = request.ClassRoomId,
                StudentIds = request.StudentIds
            };

            await _classRoomStudentRepository.InsertUpdateClassRoomStudentAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = model.ClassRoomStudentId }, model);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ClassRoomStudent), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateAssignment(int id, [FromBody] ClassRoomStudentRequestDto request)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "ID must be greater than zero." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var model = new ClassRoomStudent
            {
                ClassRoomStudentId = id,
                ClassRoomId = request.ClassRoomId,
                StudentIds = request.StudentIds
            };

            await _classRoomStudentRepository.InsertUpdateClassRoomStudentAsync(model);
            return Ok(model);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "ID must be greater than zero." });
            }

            int rowsAffected = await _classRoomStudentRepository.DeleteClassRoomStudentAsync(id);
            if (rowsAffected == 0)
            {
                return NotFound(new { Message = $"ClassRoomStudent with ID {id} was not found." });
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

            var items = await _classRoomStudentRepository.GetClassRoomStudentAsync() ?? new List<ClassRoomStudent>();
            var columns = new Dictionary<string, Func<ClassRoomStudent, object?>>
            {
                { "Grade", c => c.Grade },
                { "Section", c => c.Section },
                { "Student Name", c => c.Name }
            };

            var fileBytes = _excelExportService.ExportToExcel(items, "ClassStudent", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ClassStudent.xlsx");
        }
    }
}
