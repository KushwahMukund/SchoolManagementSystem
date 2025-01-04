using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using System.Data;

namespace SchoolManagementSystem2.Controllers
{
    public class IssueController : Controller
    {
        private readonly IIssueRepository _issueRepository;
        private readonly IStudentRepository _studentRepository;
        public IssueController(IIssueRepository issueRepository,IStudentRepository studentRepository)
        {
            _issueRepository = issueRepository;
            _studentRepository = studentRepository;
        }

        public IActionResult Index(int pageNo=1)
        {
            ViewBag.SelectedMenu = "Issue";
            return View(_issueRepository.GetIssueList(pageNo,ConstantHelper.PageSize));
        }
        [HttpPost]
        public IActionResult Export()
        {
            DataTable dt = new DataTable("Issue");
            dt.Columns.AddRange(new DataColumn[3] { new DataColumn("Student Name"),
                                        new DataColumn("Issue Type"),
                                        new DataColumn("Is Resolved")

                                        });

            var issues = _issueRepository.GetIssue();
            ;

            foreach (var issue in issues)
            {
                dt.Rows.Add(issue.Name, issue.Type, issue.IsResolved);
            }

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Issue.xlsx");
                }
            }
        }
        [HttpGet]
        public IActionResult Create(int? id)
        {
            ViewBag.SelectedMenu = "Issue";
            var issue = new Issue();
            if(id.HasValue)
            {
                issue = _issueRepository.GetIssueById(id);
            }
            issue.Students = _studentRepository.GetStudentName();
            return View(issue);
        }
        [HttpPost]
        public IActionResult Create(Issue I)
        {
            _issueRepository.InsertUpdateIssue(I);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int? id)
        {
            _issueRepository.DeleteIssue(id);
            return RedirectToAction("Index");
        }

    }
}
