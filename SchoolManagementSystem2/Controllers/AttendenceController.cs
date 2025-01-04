using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;

using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;

namespace SchoolManagementSystem2.Controllers
{
    public class AttendenceController : Controller
    {

        private readonly IAttendenceRepository _attendenceRepository;
        private readonly IClassRoomRepository _classRoomRepository;
        private readonly IClassRoomStudentRepository _classRoomStudentRepository;
        // private readonly ILoginRepository _LoginRepository;
        private readonly ISession _session;

        public AttendenceController(IAttendenceRepository attendenceRepository, IClassRoomRepository classRoomRepository, IClassRoomStudentRepository classRoomStudentRepository, IHttpContextAccessor HttpContextAccessor)
        {
            _attendenceRepository = attendenceRepository;
            _classRoomRepository = classRoomRepository;
            _classRoomStudentRepository = classRoomStudentRepository;
            // _LoginRepository = LoginRepository;
            _session = HttpContextAccessor.HttpContext.Session;
        }
        public IActionResult Index()
        {

            return View();
        }

        [HttpGet]
        public IActionResult Create(int? id)
        {

            ViewBag.SelectedMenu = "Attendence";
            var attendence = new Attendence();
            
            attendence.ClassRooms = _classRoomRepository.GetClassRoomName();
           

            return View(attendence);
        }

        [HttpPost]
        public PartialViewResult GetStudentDetail(int classRoomId)
        {

            var classRoomStudents = _classRoomStudentRepository.GetClassStudentNameAttendence(classRoomId);
            return PartialView("~/Views/Shared/_Attendence.cshtml", classRoomStudents);
        }

       
        public IActionResult Insert(int classRoomId, string students)
        {
            
            var attendances = JsonConvert.DeserializeObject<List<Attendence>>(students);
            foreach (var item in attendances)
            {
                var attendence = new Attendence()
                {
                    StudentId = item.StudentId,
                    TeacherId = (int)_session.GetInt32("TeacharId"),
                    ClassRoomId = classRoomId,
                    Status = item.Status
                };

                _attendenceRepository.InsertUpdateAttendence(attendence);

            }
           
                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = "Attendence Successfully";
            

            return PartialView("~/Views/Shared/_MessagePartial.cshtml");
        }
    }
}
