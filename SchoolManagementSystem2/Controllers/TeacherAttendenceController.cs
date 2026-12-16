using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;

namespace SchoolManagementSystem2.Controllers
{
    [Authorize]
    public class TeacherAttendenceController : Controller
    {
        private readonly ITeacherAttendenceRepository _teacherAttendenceRepository;
        private readonly ITeacherRepository _teacherRepository;

        public TeacherAttendenceController(ITeacherAttendenceRepository teacherAttendenceRepository, ITeacherRepository teacherRepository)
        {
            _teacherAttendenceRepository = teacherAttendenceRepository;
            _teacherRepository = teacherRepository;
        }   

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.SelectedMenu = "TeacherAttendence";
            var teachers = new List<Teacher>();
            try
            {
                teachers = await _teacherRepository.GetTeacherAttendenceAsync() ?? new List<Teacher>();
            }
            catch
            {
                teachers = new List<Teacher>();
            }
            return View(teachers);
        }

        [HttpGet]
        public async Task<IActionResult> GetTeacherPresentAndAbsent()
        {
            var teachers = new List<Teacher>();
            try
            {
                teachers = await _teacherRepository.GetTeacherAttendenceAsync() ?? new List<Teacher>();
            }
            catch
            {
                teachers = new List<Teacher>();
            }
            return View(teachers);
        }

        [HttpPost]
        public async Task<IActionResult> Insert(string? teachers)
        {
            if (string.IsNullOrWhiteSpace(teachers))
            {
                TempData["MessageCode"] = MessageCodeEnum.Warning.GetHashCode();
                TempData["Messages"] = "No teacher attendance data provided.";
                return PartialView("~/Views/Shared/_MessagePartial.cshtml");
            }

            try
            {
                var teacherAttendances = JsonConvert.DeserializeObject<List<TeacherAttendence>>(teachers);
                if (teacherAttendances != null && teacherAttendances.Count > 0)
                {
                    foreach (var item in teacherAttendances)
                    {
                        var teacherAttendence = new TeacherAttendence
                        {
                            TeacherId = item.TeacherId,
                            Status = item.Status
                        };

                        await _teacherAttendenceRepository.InsertUpdateTeacherAttendenceAsync(teacherAttendence);
                    }

                    TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                    TempData["Messages"] = "Attendance saved successfully.";
                }
                else
                {
                    TempData["MessageCode"] = MessageCodeEnum.Warning.GetHashCode();
                    TempData["Messages"] = "No valid teacher attendance records provided.";
                }
            }
            catch
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Failed to save teacher attendance. Please try again.";
            }

            return PartialView("~/Views/Shared/_MessagePartial.cshtml");
        }
    }
}
