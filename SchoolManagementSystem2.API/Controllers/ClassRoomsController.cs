using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.API.Models;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Export;

namespace SchoolManagementSystem2.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ClassRoomsController : ControllerBase
    {
        private readonly IClassRoomRepository _classRoomRepository;
        private readonly IExcelExportService? _excelExportService;

        public ClassRoomsController(
            IClassRoomRepository classRoomRepository,
            IExcelExportService? excelExportService = null)
        {
            _classRoomRepository = classRoomRepository;
            _excelExportService = excelExportService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<ClassRoom>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetClassRooms(
            [FromQuery] int pageNo = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            if (pageNo < 1) pageNo = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var trimmed = search?.Trim();
            var result = string.IsNullOrWhiteSpace(trimmed)
                ? await _classRoomRepository.GetClassroomListAsync(pageNo, pageSize)
                : await _classRoomRepository.GetClassroomListAsync(pageNo, pageSize, trimmed);

            return Ok(result);
        }

        [HttpGet("all")]
        [ProducesResponseType(typeof(List<ClassRoom>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllClassRooms()
        {
            var rooms = await _classRoomRepository.GetClassRoomNameAsync() ?? new List<ClassRoom>();
            return Ok(rooms);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ClassRoom), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetClassRoomById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "ClassRoom ID must be greater than zero." });
            }

            var classRoom = await _classRoomRepository.GetClassRoomByIdAsync(id);
            if (classRoom == null || classRoom.ClassRoomId == 0)
            {
                return NotFound(new { Message = $"ClassRoom with ID {id} was not found." });
            }

            return Ok(classRoom);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ClassRoom), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateClassRoom([FromBody] ClassRoomRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var classRoom = new ClassRoom
            {
                Section = request.Section.Trim(),
                Grade = request.Grade.Trim(),
                TeacherId = request.TeacherId
            };

            int savedId = await _classRoomRepository.InsertUpdateClassRoomAsync(classRoom);
            if (savedId > 0)
            {
                classRoom.ClassRoomId = savedId;
            }
            return CreatedAtAction(nameof(GetClassRoomById), new { id = classRoom.ClassRoomId }, classRoom);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ClassRoom), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateClassRoom(int id, [FromBody] ClassRoomRequestDto request)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "ClassRoom ID must be greater than zero." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var classRoom = new ClassRoom
            {
                ClassRoomId = id,
                Section = request.Section.Trim(),
                Grade = request.Grade.Trim(),
                TeacherId = request.TeacherId
            };

            await _classRoomRepository.InsertUpdateClassRoomAsync(classRoom);
            return Ok(classRoom);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteClassRoom(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "ClassRoom ID must be greater than zero." });
            }

            int rowsAffected = await _classRoomRepository.DeleteClassRoomAsync(id);
            if (rowsAffected == 0)
            {
                return NotFound(new { Message = $"ClassRoom with ID {id} was not found." });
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

            var rooms = await _classRoomRepository.GetClassRoomNameAsync() ?? new List<ClassRoom>();
            var columns = new Dictionary<string, Func<ClassRoom, object?>>
            {
                { "Grade", c => c.Grade },
                { "Section", c => c.Section },
                { "Teacher Name", c => c.Name }
            };

            var fileBytes = _excelExportService.ExportToExcel(rooms, "ClassRoom", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ClassRoom.xlsx");
        }
    }
}
