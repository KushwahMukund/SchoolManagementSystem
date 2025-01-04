using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using System.Data;

namespace SchoolManagementSystem2.Controllers
{
    public class ExamController : Controller
    {
        private readonly IExamRepository _examRepository;
        public ExamController(IExamRepository examRepository)
        {
            _examRepository = examRepository;
        }
        public IActionResult Index(int pageNo=1)
        {
            ViewBag.SelectedMenu = "Exam";
            return View(_examRepository.GetExamDetail(pageNo,ConstantHelper.PageSize));
        }
        [HttpPost]
        public IActionResult Export()
        {
            DataTable dt = new DataTable("Exam");
            dt.Columns.AddRange(new DataColumn[3] { new DataColumn("Name"),
                                        new DataColumn("Exam Type"),
                                        new DataColumn("Date")

                                        });

            var exams = _examRepository.GetExamByType();
            ;

            foreach (var exam in exams)
            {
                dt.Rows.Add(exam.Name, exam.ExamTypeDescription, exam.ExamDate);
            }

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Exam.xlsx");
                }
            }
        }
        [HttpGet]
        public IActionResult Create(int id)
        {
            ViewBag.SelectedMenu = "Exam";
            var exam = _examRepository.GetExamById(id);
           
            return View(exam);
        }

        [HttpPost]
        public IActionResult Create(Exam E)
        {
           var r= _examRepository.InsertUpdateExam(E);
            return RedirectToAction("Index");
        }


        
        public IActionResult Delete(int? id)
        {
            _examRepository.DeleteExam(id);
            return RedirectToAction("Index");
        }

    }
}
