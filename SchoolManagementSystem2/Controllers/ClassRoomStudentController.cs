using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using System.Data;

namespace SchoolManagementSystem2.Controllers
{
    public class ClassRoomStudentController : Controller
    {
        private readonly IClassRoomStudentRepository _classRoomStudentRepository;
        private readonly IClassRoomRepository _classRoomRepository;
        private readonly IStudentRepository _studentRepository;
        public ClassRoomStudentController(IClassRoomStudentRepository classRoomStudentRepository, IClassRoomRepository classRoomRepository, IStudentRepository studentRepository)
        {
            _classRoomStudentRepository = classRoomStudentRepository;
            _classRoomRepository = classRoomRepository;
            _studentRepository = studentRepository;     
        }
        public IActionResult Index(int pageNo=1)
        {
            ViewBag.SelectedMenu = "ClassRoomStudent";
            _studentRepository.GetStudentList(pageNo, ConstantHelper.PageSize, 1);
            var CRS = _classRoomStudentRepository.GetClassRoomStudentList(pageNo, ConstantHelper.PageSize);
             
            return View(CRS);
        }
        [HttpPost]
        public IActionResult Export()
        {
            DataTable dt = new DataTable("ClassStudent");
            dt.Columns.AddRange(new DataColumn[3] { new DataColumn("Student"),
                                        new DataColumn("Grade"),
                                        new DataColumn("Section")

                                        });

            var classRoomStudents = _classRoomStudentRepository.GetClassRoomStudent();
            ;

            foreach (var classRoomStudent in classRoomStudents)
            {
                dt.Rows.Add(classRoomStudent.Name, classRoomStudent.Grade, classRoomStudent.Section);
            }

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ClassStudent.xlsx");
                }
            }
        }

        public IActionResult Create(int? id)
        {
            ViewBag.SelectedMenu = "ClassRoomStudent";
            var classRoomStudent = new ClassRoomStudent();
            if(id.HasValue)
            {
                classRoomStudent = _classRoomStudentRepository.GetClassRoomStudentById(id);
            }
            classRoomStudent.ClassRooms = _classRoomRepository.GetClassRoomName();
            classRoomStudent.Students = _studentRepository.GetStudentName();
            return View(classRoomStudent);
        }


        [HttpPost]
        public IActionResult Create(ClassRoomStudent crs)
        {
            _classRoomStudentRepository.InsertUpdateClassRoomStudent(crs);
            return RedirectToAction("Index");

        }


        public IActionResult Delete(int? id)
        {
             _classRoomStudentRepository.DeleteClassRoomStudent(id);
            return RedirectToAction("Index");
        }
    }
}
