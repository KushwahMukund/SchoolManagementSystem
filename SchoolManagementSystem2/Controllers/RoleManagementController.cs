using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;

namespace SchoolManagementSystem2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleManagementController : Controller
    {
        private readonly IRoleManagementRepository _roleManagementRepository;
        private readonly ILogger<RoleManagementController> _logger;

        public RoleManagementController(
            IRoleManagementRepository roleManagementRepository,
            ILogger<RoleManagementController> logger)
        {
            _roleManagementRepository = roleManagementRepository;
            _logger = logger;
        }

        [HttpGet]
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

        [HttpPost]
        public async Task<PartialViewResult> GetRoleDetails(int roleType)
        {
            var role = await _roleManagementRepository.GetRoleManagementListByRoleTypeAsync(roleType);
            return PartialView("~/Views/Shared/_RoleManagement.cshtml", role);
        }

        [HttpPost]
        public async Task<IActionResult> Create(int roleType, string? details)
        {
            if (roleType == 0)
            {
                TempData["MessageCode"] = MessageCodeEnum.Warning.GetHashCode();
                TempData["Messages"] = "Please select a valid role.";
                return PartialView("~/Views/Shared/_MessagePartial.cshtml");
            }

            if (string.IsNullOrWhiteSpace(details))
            {
                TempData["MessageCode"] = MessageCodeEnum.Warning.GetHashCode();
                TempData["Messages"] = "No role permissions details supplied.";
                return PartialView("~/Views/Shared/_MessagePartial.cshtml");
            }

            try
            {
                var roleDetails = JsonConvert.DeserializeObject<List<RoleDetail>>(details);
                if (roleDetails != null)
                {
                    foreach (var item in roleDetails)
                    {
                        await _roleManagementRepository.InsertUpdateRoleAsync(roleType, 1, item.ScreenId, item.IsAdd, item.IsEdit, item.IsDelete);
                    }

                    TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                    TempData["Messages"] = "Role permissions saved successfully.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to deserialize or save role permissions for Role {Role}", roleType);
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "An error occurred while saving role permissions.";
            }

            return PartialView("~/Views/Shared/_MessagePartial.cshtml");
        }
    }
}
