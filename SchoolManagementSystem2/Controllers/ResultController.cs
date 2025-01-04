using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Newtonsoft.Json;
//using NuGet.Protocol;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using System.Data;

namespace SchoolManagementSystem2.Controllers
{
    public class ResultController : Controller
    {
        private readonly IResultRepository _resultRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IExamRepository _examRepository;
        private readonly IClassRoomRepository _classRoomRepository;
        private readonly IClassRoomStudentRepository _classRoomStudentRepository;
        public ResultController(IResultRepository resultRepository, ISubjectRepository subjectRepository, IStudentRepository studentRepository, IExamRepository examRepository, IClassRoomRepository classRoomRepository, IClassRoomStudentRepository classRoomStudentRepository)
        {
            _resultRepository = resultRepository;
            _subjectRepository = subjectRepository;
            _studentRepository = studentRepository;
            _examRepository = examRepository;
            _classRoomRepository = classRoomRepository;
            _classRoomStudentRepository = classRoomStudentRepository;   
        }


        public IActionResult Index(int pageNo = 1)
        {
            ViewBag.SelectedMenu = "Result";
            var result = _resultRepository.GetResultList(pageNo, ConstantHelper.PageSize);
            return View(result);
        }
        [HttpPost]
        public IActionResult Export()
        {
            DataTable dt = new DataTable("Result");
            dt.Columns.AddRange(new DataColumn[4] { new DataColumn("Student Name"),
                                        new DataColumn("Subject Name"),
                                        new DataColumn("Exam Type"),
                                        new DataColumn("Marks")

                                        });

            var results = _resultRepository.GetResult();
            ;

            foreach (var result in results)
            {
                dt.Rows.Add(result.StudentName, result.SubjcetName, result.ExamTypeDescription,result.Marks);
            }

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Result.xlsx");
                }
            }
        }

        [HttpGet]
        public IActionResult Create(int? id)
        {
            ViewBag.SelectedMenu = "Result";
            var result = new Result();
            if(id.HasValue)
            {
                result = _resultRepository.GetResultById((int)id);
                
            }
            result.ClassRooms = _classRoomRepository.GetClassRoomName();
            
            result.exams = _examRepository.GetExamByType();
           
            return View(result);
        }
        [HttpPost]
        public PartialViewResult GetStudentName(int classRoomId)
        {

            var classRoomStudents = _classRoomStudentRepository.GetClassStudentNameForResult(classRoomId);
            return PartialView("~/Views/Shared/_Result.cshtml", classRoomStudents);
        }
        [HttpPost]
        public PartialViewResult GetSubjectName(int classRoomId)
        {

            var subjectName = _subjectRepository.GetSubjectNameByClassRoomId(classRoomId);
            return PartialView("~/Views/Shared/_ResultEntry.cshtml", subjectName);
        }

        [HttpPost]
        public IActionResult Create(Result R)
        {
           var isValid= _resultRepository.InserUpdateResult(R);
            if(isValid==0)
            {
                return RedirectToAction("Index");
            }
                
            else
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] ="This subject is already declear";
            }
            var result =new  Result();
            result.ClassRooms = _classRoomRepository.GetClassRoomName();
            
            result.exams = _examRepository.GetExamByType();
            return View(result);
        }

        public IActionResult Delete(int? id)
        {
            _resultRepository.DeleteResult(id);
            return RedirectToAction("Index");
        }


        public IActionResult Insert(int classRoomId, int studentId, int examId, string subjects)
        {

            
            var subjectAndmarks = JsonConvert.DeserializeObject<List<Result>>(subjects);
            
            foreach (var item in subjectAndmarks)
            {
                var result = new Result()
                {

                    StudentId = studentId,
                    ClassRoomId = classRoomId,
                    ExamId = examId,
                    SubjectId = item.SubjectId,
                    Marks=item.Marks
                   
                   
                };

                _resultRepository.InserUpdateResult(result);

            }

            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = "Add Marks Successfully";


            return PartialView("~/Views/Shared/_MessagePartial.cshtml");
        }



    }
}
