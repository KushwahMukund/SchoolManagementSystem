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
    public class TimeTablesController : ControllerBase
    {
        private readonly ITimeTableRepository _timeTableRepository;
        private readonly IExcelExportService? _excelExportService;

        public TimeTablesController(
            ITimeTableRepository timeTableRepository,
            IExcelExportService? excelExportService = null)
        {
            _timeTableRepository = timeTableRepository;
            _excelExportService = excelExportService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<TimeTable>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTimeTables(
            [FromQuery] int pageNo = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            if (pageNo < 1) pageNo = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var trimmed = search?.Trim();
            var result = string.IsNullOrWhiteSpace(trimmed)
                ? await _timeTableRepository.GetTimeTableListAsync(pageNo, pageSize)
                : await _timeTableRepository.GetTimeTableListAsync(pageNo, pageSize, trimmed);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(TimeTable), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTimeTableById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "TimeTable ID must be greater than zero." });
            }

            var timeTable = await _timeTableRepository.GetTimeTableByIdAsync(id);
            if (timeTable == null || timeTable.TimeTableId == 0)
            {
                return NotFound(new { Message = $"TimeTable with ID {id} was not found." });
            }

            return Ok(timeTable);
        }

        [HttpPost]
        [ProducesResponseType(typeof(TimeTable), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateTimeTable([FromBody] TimeTable timeTable)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int savedId = await _timeTableRepository.InsertupdateTimeTableAsync(timeTable);
            if (savedId > 0)
            {
                timeTable.TimeTableId = savedId;
            }
            return CreatedAtAction(nameof(GetTimeTableById), new { id = timeTable.TimeTableId }, timeTable);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(TimeTable), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateTimeTable(int id, [FromBody] TimeTable timeTable)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "TimeTable ID must be greater than zero." });
            }

            timeTable.TimeTableId = id;
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _timeTableRepository.InsertupdateTimeTableAsync(timeTable);
            return Ok(timeTable);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteTimeTable(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "TimeTable ID must be greater than zero." });
            }

            int rowsAffected = await _timeTableRepository.DeleteTimeTableByIdAsync(id);
            if (rowsAffected == 0)
            {
                return NotFound(new { Message = $"TimeTable with ID {id} was not found." });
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

            var items = await _timeTableRepository.GetTimeTableAsync() ?? new List<TimeTable>();
            var columns = new Dictionary<string, Func<TimeTable, object?>>
            {
                { "Day", t => t.Day },
                { "Time", t => t.Time },
                { "Subject", t => t.SubjectName },
                { "Teacher", t => t.TeacherName }
            };

            var fileBytes = _excelExportService.ExportToExcel(items, "TimeTable", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "TimeTable.xlsx");
        }
    }
}
