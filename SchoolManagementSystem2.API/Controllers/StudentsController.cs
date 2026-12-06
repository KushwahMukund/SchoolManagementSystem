using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;

namespace SchoolManagementSystem2.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(IStudentRepository studentRepository, ILogger<StudentsController> logger)
        {
            _studentRepository = studentRepository;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<Student>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStudents([FromQuery] int pageNo = 1, [FromQuery] int pageSize = 10)
        {
            if (pageNo < 1) pageNo = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var result = await _studentRepository.GetStudentListAsync(pageNo, pageSize, 0);
            return Ok(result);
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
    }
}
