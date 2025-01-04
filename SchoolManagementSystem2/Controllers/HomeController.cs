using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.SubjectRepository;
using System.Diagnostics;


namespace SchoolManagementSystem2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IResultRepository _ResultRepository;
        private readonly IAverageResultRepository _AverageResultRepository;
        private readonly ITeacherRepository _teacherRepository;
        private readonly IDirectChatRepository _chatRepository;


        public HomeController(ILogger<HomeController> logger, IResultRepository resultRepository, IAverageResultRepository averageResultRepository, ITeacherRepository teacherRepository,IDirectChatRepository directChatRepository)
        {
            _logger = logger;
            _ResultRepository = resultRepository;
            _AverageResultRepository = averageResultRepository;
            _teacherRepository = teacherRepository;
            _chatRepository= directChatRepository;  

        }

        public IActionResult Index()
        {
            ResultDetails resultDetails = new ResultDetails();
            resultDetails.Result = _ResultRepository.GetTopperResult();
            resultDetails.Teachers = _teacherRepository.GetTeachers();
            ViewBag.SelectedMenu = "Home";
            return View(resultDetails);
        }


        public JsonResult GetGraphData()
        {
            ResultDetails resultDetails = new ResultDetails();
            resultDetails.AverageResult = _AverageResultRepository.GetAverageResult();
            return Json(resultDetails);
        }

        public PartialViewResult GetTopperResult(int topperResult)
        {

            var result = _ResultRepository.GetTopperResultById(topperResult);
            return PartialView("~/Views/Shared/_TopperMarksheet.cshtml", result);
        }

        public PartialViewResult GetTeacherForChat(int TeacherId)
        {
            var teacher = _chatRepository.GetTeacherDirectChatById(TeacherId);
            return PartialView("~/Views/Shared/_DirectChat.cshtml",teacher);
        }
        public IActionResult Privacy()
        {
            return View();
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}