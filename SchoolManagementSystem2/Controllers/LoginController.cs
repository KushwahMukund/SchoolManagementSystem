using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Extensions;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.SubjectRepository;
using System.Data;

namespace SchoolManagementSystem2.Controllers
{
    public class LoginController : Controller
    {

        private readonly Repository.ILoginRepository _LoginRepository;
        private readonly IStudentRepository _StudentRepository;
        private readonly ITeacherAttendenceRepository _TeacherAttendenceRepository;
        private readonly IRoleManagementRepository _RoleManagementRepository;
        private readonly ISession session;
        
        public LoginController(Repository.ILoginRepository LoginRepository, IHttpContextAccessor HttpContextAccessor, IStudentRepository studentRepository, ITeacherAttendenceRepository teacherAttendenceRepository, IRoleManagementRepository roleManagementRepository)
        {
            _LoginRepository = LoginRepository;
            _StudentRepository = studentRepository;
           this.session = HttpContextAccessor.HttpContext.Session;
            _TeacherAttendenceRepository = teacherAttendenceRepository;
            _RoleManagementRepository = roleManagementRepository;
        }
        public IActionResult Index()
        {
            return View();
        }



        [HttpPost]
        public IActionResult Index(Login login)
        {

            var totalStudent = _StudentRepository.GetStudentName();
            var totalNewStudent = _StudentRepository.GetTotalNewStudent();
            var presentTeacher = _TeacherAttendenceRepository.GetPresentTeachers();
            var absentTeacher = _TeacherAttendenceRepository.GetAbsentTeachers();
            var roleManagement = _RoleManagementRepository.GetRoleManagementListByRoleType(login.Role);


            if (login.Email ==null || login.Password ==null || login.Role == 0)
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Fill Data Properly";
            }

            else if (login.Email == "Admin@gmail.com" && login.Password == "Admin123" && login.Role == 1)
            {
                session.Clear();

                //Role Management

                foreach (var item in roleManagement.RoleDetails)
                {
                    this.session.SetInt32(Convert.ToString(item.ScreenId), item.Hide ? 1 : 0);
                    this.session.SetObject(Convert.ToString("Screen" + item.ScreenId), item);
                }

                
                //getStudents Numbers
                this.session.SetInt32("TotalStudent", totalStudent.Count);
                this.session.SetInt32("TotalNewStudent", totalNewStudent.Count);
                HttpContext.Session.SetString("RoleType", "Admin");
                HttpContext.Session.SetString("Image", "Admin");


                //getPresent and absent teacher number
                this.session.SetInt32("PresentTeacher", presentTeacher.Count);
                this.session.SetInt32("AbsentTeacher", absentTeacher.Count);


                //TempData["msg"] = "You are welcome to Admin Section";
                //return RedirectToAction("Teacher/Index");
                return Redirect("Home/Index");

            }

            else if (login.Email!= "Admin@gmail.com"  && login.Password!= "Admin123" && login.Role!=1 && _LoginRepository.TeacherLogin(login) == 1)
            {
                if (login.Role==2)
                {
                    //getTeacherByUserId
                    Teacher teacher = _LoginRepository.GetTeacherByName(login.Email);
                    this.session.SetString("Image", teacher.Image);
                    this.session.SetString("UserId", teacher.Name);
                    this.session.SetInt32("TeacharId", teacher.TeacherId);
                    this.session.SetInt32("RoleDetails", roleManagement.RoleDetails.Count);

                    foreach (var item in roleManagement.RoleDetails)
                    {
                        this.session.SetInt32(Convert.ToString(item.ScreenId), item.Hide ? 1 : 0);
                        this.session.SetObject(Convert.ToString("Screen"+item.ScreenId),  item);
                        

                    }



                    HttpContext.Session.SetString("RoleType", "Teacher");

                    //getStudents Numbers
                    this.session.SetInt32("TotalStudent", totalStudent.Count);
                    this.session.SetInt32("TotalNewStudent", totalNewStudent.Count);


                    //getPresent and absent teacher number
                    this.session.SetInt32("PresentTeacher", presentTeacher.Count);
                    this.session.SetInt32("AbsentTeacher", absentTeacher.Count);


                    //TempData["msg"] = "You are welcome to Admin Section";
                    //return RedirectToAction("Teacher/Index");
                    return Redirect("Home/Index");
                }
                else
                {

                    session.Clear();

                    foreach (var item in roleManagement.RoleDetails)
                    {
                        this.session.SetInt32(Convert.ToString(item.ScreenId), item.Hide ? 1 : 0);
                        this.session.SetObject(Convert.ToString("Screen" + item.ScreenId), item);
                    }
                    Student student = _LoginRepository.GetStudentByEmail(login.Email);
                    this.session.SetString("Image", student.Image);
                    this.session.SetString("UserId", student.Name);
                    this.session.SetInt32("TeacharId", student.StudentId);
                    HttpContext.Session.SetString("RoleType", "Student");
                    //getStudents Numbers
                    this.session.SetInt32("TotalStudent", totalStudent.Count);
                    this.session.SetInt32("TotalNewStudent", totalNewStudent.Count);
                    

                    //getPresent and absent teacher number
                    this.session.SetInt32("PresentTeacher", presentTeacher.Count);
                    this.session.SetInt32("AbsentTeacher", absentTeacher.Count);


                    //TempData["msg"] = "You are welcome to Admin Section";
                    //return RedirectToAction("Teacher/Index");
                    return Redirect("Home/Index");

                }
                  

            }
            else
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Invalid UserId Or Password";
            }
            return View();
        }
    }
}
