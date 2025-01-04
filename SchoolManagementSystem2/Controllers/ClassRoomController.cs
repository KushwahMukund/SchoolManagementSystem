using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.SubjectRepository;
using System.Data;

namespace SchoolManagementSystem2.Controllers
{
    public class ClassRoomController : Controller
    {
        private readonly IClassRoomRepository _classRoomRepository;
        private readonly ITeacherRepository _teacherRepository;
        public ClassRoomController(IClassRoomRepository classRoomRepository,
            ITeacherRepository teacherRepository)
        {
            _classRoomRepository = classRoomRepository;
            _teacherRepository = teacherRepository;
        }
        public IActionResult Index(int pageNo=1)
        {
            ViewBag.SelectedMenu = "ClassRoom";
            return View(_classRoomRepository.GetClassroomList(pageNo, ConstantHelper.PageSize));
        }
        [HttpPost]
        public IActionResult Export()
        {
            DataTable dt = new DataTable("Class");
            dt.Columns.AddRange(new DataColumn[3] { new DataColumn("Section"),
                                        new DataColumn("Grade"),
                                        new DataColumn("Teacher")
                                        
                                        });

            var classRooms = _classRoomRepository.GetClassRoomName();
            ;

            foreach (var classRoom in classRooms)
            {
                dt.Rows.Add(classRoom.Section, classRoom.Grade, classRoom.Name);
            }

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Class.xlsx");
                }
            }
        }


        [HttpGet]
       public IActionResult Create(int? id)
        {
            ViewBag.SelectedMenu = "ClassRoom";
            var classRoom = new ClassRoom();
            if (id.HasValue)
            {
                classRoom = _classRoomRepository.GetClassRoomById(id);
            }
            classRoom.Teachers = _teacherRepository.GetTeachers();
            return View(classRoom);  
        }

        [HttpPost]
        public IActionResult Create(ClassRoom cr)
        {
            _classRoomRepository.InsertUpdateClassRoom(cr);
                return RedirectToAction("Index");
   
        }

        public IActionResult Delete(int? id)
        {
            var t = _classRoomRepository.DeleteClassRoom(id);
            return RedirectToAction("Index");
        }

    }
}
