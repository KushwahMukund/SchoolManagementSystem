using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using System.Data;

namespace SchoolManagementSystem2.Controllers
{
    public class SubjectController : Controller
    { 
        private readonly ISubjectRepository _subjectRepository;
        public SubjectController(ISubjectRepository subjectRepository)
        {
            _subjectRepository = subjectRepository;
        }

        public IActionResult Index(int pageNo=1)
        {
            ViewBag.SelectedMenu = "Subject";
            return View(_subjectRepository.GetSubjectList(pageNo,ConstantHelper.PageSize));
        }

        [HttpPost]
        public IActionResult Export()
        {
            DataTable dt = new DataTable("Subject");
            dt.Columns.AddRange(new DataColumn[3] { new DataColumn("Name"),
                                        new DataColumn("Grade"),
                                        new DataColumn("Description"),
                                       
                                        });

            var subjects = _subjectRepository.GetSubjectByName();
            ;

            foreach (var subject in subjects)
            {
                dt.Rows.Add(subject.Name, subject.Grade, subject.Description);
            }

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Subject.xlsx");
                }
            }
        }




        [HttpGet]
        public IActionResult Create(int? id)
        {
            ViewBag.SelectedMenu = "Subject";
            if (id.HasValue)
            {
                var S = _subjectRepository.GetSubjectById(id);
                return View(S); 
            }
            return View();
        }

        [HttpPost]
        public IActionResult Create(Subject S)

        {
            _subjectRepository.InsertUpdateSubject(S);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int? id)
        {
            _subjectRepository.DeleteSubject(id);
            return RedirectToAction("Index");

        }
    }
}
