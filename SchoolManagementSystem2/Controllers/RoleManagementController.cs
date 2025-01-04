//using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;


namespace SchoolManagementSystem2.Controllers
{
    public class RoleManagementController : Controller
    {

        private readonly IRoleManagementRepository _roleManagementRepository;
        
        public RoleManagementController(IRoleManagementRepository roleManagementRepository)
        {
            _roleManagementRepository = roleManagementRepository;
           
        }
        public IActionResult Index()
        {

            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.SelectedMenu = "RoleManagement";
            return View();
        }

        public PartialViewResult GetRoleDetails(int roleType)
        {

            var role = _roleManagementRepository.GetRoleManagementListByRoleType(roleType);
            return PartialView("~/Views/Shared/_RoleManagement.cshtml", role);
        }
        [HttpPost]
        public IActionResult Create(int roleType, string details)
        {

            if(roleType == 0)
            {
                TempData["MessageCode"] = MessageCodeEnum.Warning.GetHashCode();
                TempData["Messages"] = "Select Role";
                return PartialView("~/Views/Shared/_MessagePartial.cshtml");

            }
            else
            {
                var roleManagements = JsonConvert.DeserializeObject<List<RoleDetail>>(details);
                foreach (var item in roleManagements)
                {
                    _roleManagementRepository.InsertUpdateRole(roleType, 1, item.ScreenId, item.IsAdd, item.IsEdit, item.IsDelete);
                }
                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = "Insert Successfully";


                return PartialView("~/Views/Shared/_MessagePartial.cshtml");
            }
            
        }

    }
}