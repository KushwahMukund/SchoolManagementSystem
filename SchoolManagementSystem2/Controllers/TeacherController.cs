using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OfficeOpenXml;
//using OfficeOpenXml.Style;
//using OfficeOpenXml.Table;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.SubjectRepository;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;



//using System.IO;
//using System.Data;
//using System.Linq;
//using ClosedXML.Excel;
//using Microsoft.AspNetCore.Mvc;


namespace SchoolManagementSystem2.Controllers
{
    public class TeacherController : Controller
    {
        private readonly ITeacherRepository _TeacherRepository;
        public TeacherController(ITeacherRepository teacherRepository)
        {
            _TeacherRepository = teacherRepository;
        }

        public IActionResult Index(int pageNo=1)
        {
            ViewBag.SelectedMenu = "Teacher";
            return View(_TeacherRepository.GetTeacherList(pageNo, ConstantHelper.PageSize)) ;

        }



        [HttpPost]
        public IActionResult Export()
        {
            DataTable dt = new DataTable("Teacher");
            dt.Columns.AddRange(new DataColumn[5] { new DataColumn("Name"),
                                        new DataColumn("Email"),
                                        new DataColumn("Date Of Birth"),
                                        new DataColumn("Phone"),
                                        new DataColumn("Date Of Joining"),
                                        
                                        });

            var teachers = _TeacherRepository.GetTeachers();
 ;

            foreach (var teacher in teachers)
            {
                dt.Rows.Add(teacher.Name,teacher.Email,teacher.DOB,teacher.Phone,teacher.DateOfJoining);
            }

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Teacher.xlsx");
                }
            }
        }

        

        [HttpGet]
        public IActionResult Create(int? id)
        {
            ViewBag.SelectedMenu = "Teacher";
            if (id.HasValue)
            {
               var s= _TeacherRepository.GetTeacherById((int)id);
               return View(s);
            }

            return View();
        }

        [HttpPost]
        public IActionResult Create(Teacher T)
        {
            ViewBag.Password =T.Password;
            ViewBag.ConfirmPassword = T.ComfermPassword;
            int isValid = _TeacherRepository.InsertUpdateTeacher(T);
            if (isValid == 0)
                return RedirectToAction("Index");
            else
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "EmailId is already exist";
            }
            return View();            
        }

        public IActionResult Delete(int? id)
        {
            var t = _TeacherRepository.DeleteTeacher(id);
            return RedirectToAction("Index");
        }
             
    }
}
