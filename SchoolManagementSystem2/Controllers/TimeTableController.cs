using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.SubjectRepository;
using System.Data;

namespace SchoolManagementSystem2.Controllers
{
    public class TimeTableController : Controller
    {
        private readonly ITimeTableRepository _timeTableRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly ITeacherRepository _teacherRepository;


        public TimeTableController(ITimeTableRepository timeTableRepository, ISubjectRepository subjectRepository,ITeacherRepository teacherRepository)
        {
            _timeTableRepository = timeTableRepository;
            _subjectRepository = subjectRepository;
            _teacherRepository = teacherRepository;
        }

        public IActionResult Index(int pageNo=1)
        {

            ViewBag.SelectedMenu = "TimeTable";
            return View(_timeTableRepository.GetTimeTableList(pageNo, ConstantHelper.PageSize));
        }

        [HttpPost]
        public IActionResult Export()
        {
            DataTable dt = new DataTable("TimeTable");
            dt.Columns.AddRange(new DataColumn[4] { new DataColumn("Teacher"),
                                        new DataColumn("Day"),
                                        new DataColumn("Time"),
                                        new DataColumn("Subject")
                                        });

            var timeTables = _timeTableRepository.GetTimeTable();
            ;

            foreach (var timeTable in timeTables)
            {
                dt.Rows.Add(timeTable.TeacherName, timeTable.Day, timeTable.Time,timeTable.SubjectName);
            }

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "TimeTable.xlsx");
                }
            }
        }

        [HttpGet]
        public IActionResult Create(int? id)
        {
            ViewBag.SelectedMenu = "TimeTable";
            var timeTable = new TimeTable();
            if(id.HasValue)
            {
                timeTable = _timeTableRepository.GetTimeTableById(id);
            }
            timeTable.teachers = _teacherRepository.GetTeachers();
            timeTable.Subjects = _subjectRepository.GetSubjectByName();
            return View(timeTable);
        }

        [HttpPost]
        public IActionResult Create(TimeTable Tt)
        {
            var isValid=_timeTableRepository.InsertupdateTimeTable(Tt);
            if(isValid==0)
            return RedirectToAction("Index");
            else
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Teacher Is already available for this subject";
            }

            var timeTable = new TimeTable();
  
            timeTable.teachers = _teacherRepository.GetTeachers();
            timeTable.Subjects = _subjectRepository.GetSubjectByName();
            return View(timeTable);
            
        }


        public IActionResult Delete(int? id)
        {
            _timeTableRepository.DeleteTimeTableById(id);
            return RedirectToAction("Index");
        }
    }
}
