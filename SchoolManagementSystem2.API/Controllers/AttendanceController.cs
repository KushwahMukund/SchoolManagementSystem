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
        private readonly IClassRoomRepository? _classRoomRepository;
        private readonly ITeacherRepository? _teacherRepository;

        public AttendanceController(
            IAttendenceRepository attendenceRepository,
            IClassRoomStudentRepository classRoomStudentRepository,
            IClassRoomRepository? classRoomRepository = null,
            ITeacherRepository? teacherRepository = null)
        {
            _attendenceRepository = attendenceRepository;
            _classRoomStudentRepository = classRoomStudentRepository;
            _classRoomRepository = classRoomRepository;
            _teacherRepository = teacherRepository;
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

            int teacherId = await ResolveTeacherIdAsync(request);
            if (teacherId <= 0)
            {
                return BadRequest(new { Message = "Unable to determine a valid teacher for this class room." });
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

        private async Task<int> ResolveTeacherIdAsync(AttendanceBulkRequestDto request)
        {
            if (request.TeacherId.HasValue && request.TeacherId.Value > 0)
            {
                return request.TeacherId.Value;
            }

            var role = User.FindFirstValue("RoleType") ?? User.FindFirstValue(ClaimTypes.Role);
            if (string.Equals(role, "Teacher", StringComparison.OrdinalIgnoreCase))
            {
                var claimId = User.FindFirstValue("EntityId") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(claimId, out int parsed) && parsed > 0)
                {
                    return parsed;
                }
            }

            if (_classRoomRepository != null)
            {
                var classRoom = await _classRoomRepository.GetClassRoomByIdAsync(request.ClassRoomId);
                if (classRoom != null && classRoom.TeacherId > 0)
                {
                    return classRoom.TeacherId;
                }
            }

            if (_teacherRepository != null)
            {
                var teachers = await _teacherRepository.GetTeachersAsync();
                var firstTeacher = teachers?.FirstOrDefault(t => t.TeacherId > 0);
                if (firstTeacher != null)
                {
                    return firstTeacher.TeacherId;
                }
            }

            return 0;
        }
    }
}
