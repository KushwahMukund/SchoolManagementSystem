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
    public class ResultsController : ControllerBase
    {
        private readonly IResultRepository _resultRepository;
        private readonly IExcelExportService? _excelExportService;

        public ResultsController(
            IResultRepository resultRepository,
            IExcelExportService? excelExportService = null)
        {
            _resultRepository = resultRepository;
            _excelExportService = excelExportService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<Result>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetResults(
            [FromQuery] int pageNo = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            if (pageNo < 1) pageNo = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var trimmed = search?.Trim();
            var result = string.IsNullOrWhiteSpace(trimmed)
                ? await _resultRepository.GetResultListAsync(pageNo, pageSize)
                : await _resultRepository.GetResultListAsync(pageNo, pageSize, trimmed);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Result), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetResultById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Result ID must be greater than zero." });
            }

            var result = await _resultRepository.GetResultByIdAsync(id);
            if (result == null || result.ResultId == 0)
            {
                return NotFound(new { Message = $"Result with ID {id} was not found." });
            }

            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(typeof(Result), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateResult([FromBody] Result result)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int status = await _resultRepository.InserUpdateResultAsync(result);
            if (status != 0)
            {
                return Conflict(new { Message = "This subject result has already been declared." });
            }

            return CreatedAtAction(nameof(GetResultById), new { id = result.ResultId }, result);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(Result), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateResult(int id, [FromBody] Result result)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Result ID must be greater than zero." });
            }

            result.ResultId = id;
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int status = await _resultRepository.InserUpdateResultAsync(result);
            if (status != 0)
            {
                return Conflict(new { Message = "This subject result has already been declared." });
            }

            return Ok(result);
        }

        [HttpPost("bulk")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> BulkInsertMarks([FromBody] ResultBulkRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int savedCount = 0;
            foreach (var item in request.Subjects)
            {
                var result = new Result
                {
                    ClassRoomId = request.ClassRoomId,
                    StudentId = request.StudentId,
                    ExamId = request.ExamId,
                    SubjectId = item.SubjectId,
                    Marks = (int)Math.Round(item.Marks)
                };

                int status = await _resultRepository.InserUpdateResultAsync(result);
                if (status == 0)
                {
                    savedCount++;
                }
            }

            return Ok(new { Message = "Marks processed.", SavedCount = savedCount, TotalSubmitted = request.Subjects.Count });
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteResult(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Result ID must be greater than zero." });
            }

            int rowsAffected = await _resultRepository.DeleteResultAsync(id);
            if (rowsAffected == 0)
            {
                return NotFound(new { Message = $"Result with ID {id} was not found." });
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

            var results = await _resultRepository.GetResultAsync() ?? new List<Result>();
            var columns = new Dictionary<string, Func<Result, object?>>
            {
                { "Student Name", r => r.StudentName },
                { "Subject Name", r => r.SubjectName ?? r.SubjcetName },
                { "Exam Type", r => r.ExamTypeDescription },
                { "Marks", r => r.Marks }
            };

            var fileBytes = _excelExportService.ExportToExcel(results, "Result", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Result.xlsx");
        }
    }
}
