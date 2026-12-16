using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.API.Models;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;

namespace SchoolManagementSystem2.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/roles")]
    [ApiController]
    public class RoleManagementController : ControllerBase
    {
        private readonly IRoleManagementRepository _roleManagementRepository;

        public RoleManagementController(IRoleManagementRepository roleManagementRepository)
        {
            _roleManagementRepository = roleManagementRepository;
        }

        [HttpGet("screens")]
        public IActionResult GetScreens()
        {
            var screens = Enum.GetValues<RoleManagementEnum>()
                .Select(s => new { ScreenId = (int)s, Name = s.ToString() })
                .ToList();
            return Ok(screens);
        }

        [HttpGet("{roleType:int}")]
        [ProducesResponseType(typeof(RoleManagement), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRoleDetails(int roleType)
        {
            if (roleType <= 0)
            {
                return BadRequest(new { Message = "Please provide a valid roleType." });
            }

            var role = await _roleManagementRepository.GetRoleManagementListByRoleTypeAsync(roleType);
            return Ok(role);
        }

        [HttpPost("{roleType:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SaveRolePermissions(int roleType, [FromBody] RolePermissionsSaveRequestDto request)
        {
            if (roleType <= 0)
            {
                return BadRequest(new { Message = "Please select a valid role." });
            }

            if (!ModelState.IsValid || request.Details.Count == 0)
            {
                return BadRequest(new { Message = "Role permission details are required." });
            }

            foreach (var item in request.Details)
            {
                await _roleManagementRepository.InsertUpdateRoleAsync(
                    roleType,
                    1,
                    item.ScreenId,
                    item.IsAdd,
                    item.IsEdit,
                    item.IsDelete);
            }

            return Ok(new { Message = "Role permissions saved successfully.", SavedCount = request.Details.Count });
        }
    }
}
