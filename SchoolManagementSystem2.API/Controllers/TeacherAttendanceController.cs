using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.API.Models;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;

namespace SchoolManagementSystem2.API.Controllers
{
    [Authorize]
    [Route("api/teacher-attendance")]
    [ApiController]
    public class TeacherAttendanceController : ControllerBase
    {
        private readonly ITeacherAttendenceRepository _teacherAttendenceRepository;
        private readonly ITeacherRepository _teacherRepository;

        public TeacherAttendanceController(
            ITeacherAttendenceRepository teacherAttendenceRepository,
            ITeacherRepository teacherRepository)
        {
            _teacherAttendenceRepository = teacherAttendenceRepository;
            _teacherRepository = teacherRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetTeacherAttendance()
        {
            var teachers = await _teacherRepository.GetTeacherAttendenceAsync() ?? new List<Teacher>();
            var present = await _teacherAttendenceRepository.GetPresentTeachersAsync() ?? new List<TeacherAttendence>();
            var absent = await _teacherAttendenceRepository.GetAbsentTeachersAsync() ?? new List<TeacherAttendence>();

            return Ok(new
            {
                Teachers = teachers,
                PresentCount = present.Count,
                AbsentCount = absent.Count
            });
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SaveTeacherAttendance([FromBody] TeacherAttendanceBulkRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            foreach (var item in request.Teachers)
            {
                await _teacherAttendenceRepository.InsertUpdateTeacherAttendenceAsync(new TeacherAttendence
                {
                    TeacherId = item.TeacherId,
                    Status = item.Status
                });
            }

            return Ok(new { Message = "Teacher attendance saved successfully.", Count = request.Teachers.Count });
        }
    }
}
