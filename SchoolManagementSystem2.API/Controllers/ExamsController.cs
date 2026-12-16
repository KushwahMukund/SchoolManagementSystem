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
    public class ExamsController : ControllerBase
    {
        private readonly IExamRepository _examRepository;
        private readonly IExcelExportService? _excelExportService;

        public ExamsController(
            IExamRepository examRepository,
            IExcelExportService? excelExportService = null)
        {
            _examRepository = examRepository;
            _excelExportService = excelExportService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<Exam>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetExams(
            [FromQuery] int pageNo = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            if (pageNo < 1) pageNo = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var trimmed = search?.Trim();
            var result = string.IsNullOrWhiteSpace(trimmed)
                ? await _examRepository.GetExamDetailAsync(pageNo, pageSize)
                : await _examRepository.GetExamDetailAsync(pageNo, pageSize, trimmed);

            return Ok(result);
        }

        [HttpGet("all")]
        [ProducesResponseType(typeof(List<Exam>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllExams()
        {
            var exams = await _examRepository.GetExamByTypeAsync() ?? new List<Exam>();
            return Ok(exams);
        }

        [HttpGet("types")]
        public IActionResult GetExamTypes()
        {
            var types = Enum.GetValues<ExamTypeEnum>()
                .Select(e => new { Id = (int)e, Name = e.ToString() })
                .ToList();
            return Ok(types);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Exam), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetExamById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Exam ID must be greater than zero." });
            }

            var exam = await _examRepository.GetExamByIdAsync(id);
            if (exam == null || exam.ExamId == 0)
            {
                return NotFound(new { Message = $"Exam with ID {id} was not found." });
            }

            return Ok(exam);
        }

        [HttpPost]
        [ProducesResponseType(typeof(Exam), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateExam([FromBody] Exam exam)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _examRepository.InsertUpdateExamAsync(exam);
            return CreatedAtAction(nameof(GetExamById), new { id = exam.ExamId }, exam);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(Exam), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateExam(int id, [FromBody] Exam exam)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Exam ID must be greater than zero." });
            }

            exam.ExamId = id;
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _examRepository.InsertUpdateExamAsync(exam);
            return Ok(exam);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteExam(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Exam ID must be greater than zero." });
            }

            int rowsAffected = await _examRepository.DeleteExamAsync(id);
            if (rowsAffected == 0)
            {
                return NotFound(new { Message = $"Exam with ID {id} was not found." });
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

            var exams = await _examRepository.GetExamByTypeAsync() ?? new List<Exam>();
            var columns = new Dictionary<string, Func<Exam, object?>>
            {
                { "Exam Name", e => e.Name },
                { "Exam Date", e => e.ExamDate },
                { "Exam Type", e => e.ExamTypeDescription }
            };

            var fileBytes = _excelExportService.ExportToExcel(exams, "Exam", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Exam.xlsx");
        }
    }
}
