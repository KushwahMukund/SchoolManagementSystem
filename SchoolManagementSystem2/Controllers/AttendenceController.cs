using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using System.Security.Claims;

namespace SchoolManagementSystem2.Controllers
{
    [Authorize]
    public class AttendenceController : Controller
    {
        private readonly IAttendenceRepository _attendenceRepository;
        private readonly IClassRoomRepository _classRoomRepository;
        private readonly IClassRoomStudentRepository _classRoomStudentRepository;
        private readonly ITeacherRepository? _teacherRepository;
        private readonly ILogger<AttendenceController> _logger;

        public AttendenceController(
            IAttendenceRepository attendenceRepository,
            IClassRoomRepository classRoomRepository,
            IClassRoomStudentRepository classRoomStudentRepository,
            ILogger<AttendenceController> logger,
            ITeacherRepository? teacherRepository = null)
        {
            _attendenceRepository = attendenceRepository;
            _classRoomRepository = classRoomRepository;
            _classRoomStudentRepository = classRoomStudentRepository;
            _logger = logger;
            _teacherRepository = teacherRepository;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(Create));
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? id)
        {
            ViewBag.SelectedMenu = "Attendence";
            var attendence = new Attendence
            {
                ClassRooms = new List<ClassRoom>()
            };

            try
            {
                attendence.ClassRooms = await _classRoomRepository.GetClassRoomNameAsync() ?? new List<ClassRoom>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load classroom names for attendance creation.");
                attendence.ClassRooms = new List<ClassRoom>();
            }

            return View(attendence);
        }

        [HttpPost]
        public async Task<PartialViewResult> GetStudentDetail(int classRoomId)
        {
            var classRoomStudents = new List<Student>();
            try
            {
                classRoomStudents = await _classRoomStudentRepository.GetClassStudentNameAttendenceAsync(classRoomId) ?? new List<Student>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load student details for classroom {ClassRoomId}", classRoomId);
            }

            return PartialView("~/Views/Shared/_Attendence.cshtml", classRoomStudents);
        }

        [HttpPost]
        public async Task<IActionResult> Insert(int classRoomId, string? students)
        {
            if (classRoomId <= 0)
            {
                TempData["MessageCode"] = MessageCodeEnum.Warning.GetHashCode();
                TempData["Messages"] = "Please select a Class Room.";
                return PartialView("~/Views/Shared/_MessagePartial.cshtml");
            }

            if (string.IsNullOrWhiteSpace(students))
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "No attendance records provided.";
                return PartialView("~/Views/Shared/_MessagePartial.cshtml");
            }

            try
            {
                var attendances = JsonConvert.DeserializeObject<List<Attendence>>(students)?
                    .Where(a => a.StudentId > 0)
                    .ToList();

                if (attendances == null || attendances.Count == 0)
                {
                    TempData["MessageCode"] = MessageCodeEnum.Warning.GetHashCode();
                    TempData["Messages"] = "No attendance records to save.";
                    return PartialView("~/Views/Shared/_MessagePartial.cshtml");
                }

                int teacherId = await ResolveValidTeacherIdAsync(classRoomId);
                if (teacherId <= 0)
                {
                    TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                    TempData["Messages"] = "Unable to determine a valid teacher for this class room.";
                    return PartialView("~/Views/Shared/_MessagePartial.cshtml");
                }

                foreach (var item in attendances)
                {
                    var attendence = new Attendence
                    {
                        StudentId = item.StudentId,
                        TeacherId = teacherId,
                        ClassRoomId = classRoomId,
                        Status = item.Status
                    };

                    await _attendenceRepository.InsertUpdateAttendenceAsync(attendence);
                }

                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = "Attendance recorded successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to record attendance for classroom {ClassRoomId}", classRoomId);
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "An error occurred while saving attendance.";
            }

            return PartialView("~/Views/Shared/_MessagePartial.cshtml");
        }

        private async Task<int> ResolveValidTeacherIdAsync(int classRoomId)
        {
            var roleType = HttpContext.Session.GetString("RoleType")
                ?? User.FindFirstValue("RoleType")
                ?? User.FindFirstValue(ClaimTypes.Role);

            if (string.Equals(roleType, "Teacher", StringComparison.OrdinalIgnoreCase))
            {
                int sessionTeacherId = HttpContext.Session.GetInt32("TeacherId")
                    ?? HttpContext.Session.GetInt32("TeacharId")
                    ?? 0;
                if (sessionTeacherId > 0)
                {
                    return sessionTeacherId;
                }

                var claimId = User.FindFirstValue("EntityId") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(claimId, out int parsedId) && parsedId > 0)
                {
                    return parsedId;
                }
            }

            var classRoom = await _classRoomRepository.GetClassRoomByIdAsync(classRoomId);
            if (classRoom != null && classRoom.TeacherId > 0)
            {
                return classRoom.TeacherId;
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
