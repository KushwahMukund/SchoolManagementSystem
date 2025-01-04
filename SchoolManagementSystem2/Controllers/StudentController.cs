using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.SubjectRepository;
using System.Data;

namespace SchoolManagementSystem2.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentRepository _studentRepository;
       
        public StudentController(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
            
        }
        public IActionResult Index(int pageNo=1)
        {
            ViewBag.SelectedMenu = "Student";
            var students = _studentRepository.GetStudentList(pageNo, ConstantHelper.PageSize, 0);
            

            return View(students);
        }
        [HttpPost]
        public IActionResult Export()
        {
            DataTable dt = new DataTable("Student Record");
            dt.Columns.AddRange(new DataColumn[7] { new DataColumn("Name"),
                                        new DataColumn("Parents"),
                                        new DataColumn("Gender"),
                                        new DataColumn("Email"),
                                        new DataColumn("Date Of Birth"),
                                        new DataColumn("Phone"),
                                        new DataColumn("Address"),

                                        });

            var students = _studentRepository.GetStudentName();
            ;

            foreach (var student in students)
            {
                dt.Rows.Add(student.Name,student.ParentName,student.Sex, student.Email, student.DOB, student.Phone, student.Address);
            }

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "StudentRecord.xlsx");
                }
            }
        }

        [HttpGet]
        public IActionResult Create(int? id)
        {
            ViewBag.SelectedMenu = "Student";
            if (id.HasValue)
            {
                var s = _studentRepository.GetStudentById((int)id);
                return View(s);
            }

            return View();
        }

        [HttpPost]
        public IActionResult Create(Student S)
        {
            ViewBag.Password = S.Password;
            ViewBag.ConfirmPassword = S.ConfirmPassword;
            int HasValue = _studentRepository.InsertUpdateStudent(S);
            if (HasValue == 0)
            {

                return RedirectToAction("Index");
            }

            else
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "EmailId is already exist";
            }
            return View();
        }

        public IActionResult Delete(int? id)
        {
            _studentRepository.DeleteStudent(id);
            return RedirectToAction("Index");
        }
    }
}
