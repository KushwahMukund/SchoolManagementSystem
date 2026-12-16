using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.API.Models;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using System.Security.Claims;

namespace SchoolManagementSystem2.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendenceRepository _attendenceRepository;
        private readonly IClassRoomStudentRepository _classRoomStudentRepository;

        public AttendanceController(
            IAttendenceRepository attendenceRepository,
            IClassRoomStudentRepository classRoomStudentRepository)
        {
            _attendenceRepository = attendenceRepository;
            _classRoomStudentRepository = classRoomStudentRepository;
        }

        [HttpGet("classroom/{classRoomId:int}/students")]
        [ProducesResponseType(typeof(List<Student>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStudentsByClassRoom(int classRoomId)
        {
            if (classRoomId <= 0)
            {
                return BadRequest(new { Message = "ClassRoom ID must be greater than zero." });
            }

            var students = await _classRoomStudentRepository.GetClassStudentNameAttendenceAsync(classRoomId) ?? new List<Student>();
            return Ok(students);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SaveAttendance([FromBody] AttendanceBulkRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int teacherId = request.TeacherId ?? 0;
            if (teacherId <= 0)
            {
                var claimId = User.FindFirstValue("EntityId") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(claimId, out int parsed))
                {
                    teacherId = parsed;
                }
            }

            foreach (var item in request.Students)
            {
                var attendance = new Attendence
                {
                    StudentId = item.StudentId,
                    TeacherId = teacherId,
                    ClassRoomId = request.ClassRoomId,
                    Status = item.Status
                };

                await _attendenceRepository.InsertUpdateAttendenceAsync(attendance);
            }

            return Ok(new { Message = "Attendance recorded successfully.", Count = request.Students.Count });
        }
    }
}
