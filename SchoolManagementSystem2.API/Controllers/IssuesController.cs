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
    public class IssuesController : ControllerBase
    {
        private readonly IIssueRepository _issueRepository;
        private readonly IExcelExportService? _excelExportService;

        public IssuesController(
            IIssueRepository issueRepository,
            IExcelExportService? excelExportService = null)
        {
            _issueRepository = issueRepository;
            _excelExportService = excelExportService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<Issue>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetIssues(
            [FromQuery] int pageNo = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            if (pageNo < 1) pageNo = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var trimmed = search?.Trim();
            var result = string.IsNullOrWhiteSpace(trimmed)
                ? await _issueRepository.GetIssueListAsync(pageNo, pageSize)
                : await _issueRepository.GetIssueListAsync(pageNo, pageSize, trimmed);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Issue), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetIssueById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Issue ID must be greater than zero." });
            }

            var issue = await _issueRepository.GetIssueByIdAsync(id);
            if (issue == null || issue.IssueId == 0)
            {
                return NotFound(new { Message = $"Issue with ID {id} was not found." });
            }

            return Ok(issue);
        }

        [HttpPost]
        [ProducesResponseType(typeof(Issue), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateIssue([FromBody] IssueRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var issue = new Issue
            {
                StudentId = request.StudentId,
                Type = request.Type.Trim(),
                Details = request.Details.Trim(),
                IsResolved = request.IsResolved
            };

            await _issueRepository.InsertUpdateIssueAsync(issue);
            return CreatedAtAction(nameof(GetIssueById), new { id = issue.IssueId }, issue);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(Issue), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateIssue(int id, [FromBody] IssueRequestDto request)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Issue ID must be greater than zero." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var issue = new Issue
            {
                IssueId = id,
                StudentId = request.StudentId,
                Type = request.Type.Trim(),
                Details = request.Details.Trim(),
                IsResolved = request.IsResolved
            };

            await _issueRepository.InsertUpdateIssueAsync(issue);
            return Ok(issue);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteIssue(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "Issue ID must be greater than zero." });
            }

            int rowsAffected = await _issueRepository.DeleteIssueAsync(id);
            if (rowsAffected == 0)
            {
                return NotFound(new { Message = $"Issue with ID {id} was not found." });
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

            var issues = await _issueRepository.GetIssueAsync() ?? new List<Issue>();
            var columns = new Dictionary<string, Func<Issue, object?>>
            {
                { "Student Name", i => i.Name },
                { "Issue Type", i => i.Type },
                { "Is Resolved", i => i.IsResolved ? "Yes" : "No" }
            };

            var fileBytes = _excelExportService.ExportToExcel(issues, "Issue", columns);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Issue.xlsx");
        }
    }
}
