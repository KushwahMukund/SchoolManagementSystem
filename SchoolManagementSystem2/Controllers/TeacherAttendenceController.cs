using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.SubjectRepository;

namespace SchoolManagementSystem2.Controllers
{
    public class TeacherAttendenceController : Controller
    {
        private readonly ITeacherAttendenceRepository _teacherAttendenceRepository;
        private readonly ITeacherRepository _teacherRepository;

        public TeacherAttendenceController(ITeacherAttendenceRepository teacherAttendenceRepository, ITeacherRepository teacherRepository)
        {
            _teacherAttendenceRepository = teacherAttendenceRepository;
            _teacherRepository = teacherRepository;
        }   

        public IActionResult Index()
        {
            ViewBag.SelectedMenu = "TeacherAttendence";
            var teachers = _teacherRepository.GetTeacherAttendence();
            return View(teachers);
        }



        
        public IActionResult GetTeacherPresentAndAbsent()
        {

            var teachers = _teacherRepository.GetTeacherAttendence();

            return View(teachers);
        }
        

        [HttpPost]
        public IActionResult Insert(string teachers)
        {

            var teacherAttendances = JsonConvert.DeserializeObject<List<TeacherAttendence>>(teachers);
            foreach (var item in teacherAttendances)
            {
                var teacherAttendence = new TeacherAttendence()
                {
                    TeacherId = item.TeacherId,
                    Status = item.Status
                };

                _teacherAttendenceRepository.InsertUpdateTeacherAttendence(teacherAttendence);

            }

            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = "Attendence Successfully";


            return PartialView("~/Views/Shared/_MessagePartial.cshtml");
        }

    }
}
