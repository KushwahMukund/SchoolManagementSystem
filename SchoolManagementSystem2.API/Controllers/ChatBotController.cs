using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.ChatBot;
using System.Security.Claims;

namespace SchoolManagementSystem2.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ChatBotController : ControllerBase
    {
        private readonly IChatBotService _chatBotService;
        private readonly IRoleManagementRepository? _roleManagementRepository;

        public ChatBotController(
            IChatBotService chatBotService,
            IRoleManagementRepository? roleManagementRepository = null)
        {
            _chatBotService = chatBotService;
            _roleManagementRepository = roleManagementRepository;
        }

        [HttpGet("suggestions")]
        public async Task<IActionResult> GetSuggestions([FromQuery] string? currentPage = null)
        {
            var context = await BuildUserContextAsync(currentPage);
            var suggestions = _chatBotService.GetStarterSuggestions(context);
            return Ok(new
            {
                Role = context.Role,
                UserName = context.UserName,
                Suggestions = suggestions
            });
        }

        [HttpPost("ask")]
        [ProducesResponseType(typeof(ChatBotResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> Ask([FromBody] ChatBotRequest? request)
        {
            var message = (request?.Message ?? string.Empty).Trim();
            if (message.Length > 500)
            {
                message = message[..500];
            }

            var context = await BuildUserContextAsync(request?.CurrentPage);
            var response = await _chatBotService.GetReplyAsync(message, context);
            return Ok(response);
        }

        private async Task<ChatBotUserContext> BuildUserContextAsync(string? currentPage)
        {
            var role = User.FindFirstValue("RoleType")
                       ?? User.FindFirstValue(ClaimTypes.Role)
                       ?? "User";
            var userName = User.Identity?.Name ?? role;

            var restrictedScreens = new HashSet<int>();
            if (_roleManagementRepository != null && !role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                int roleTypeId = role.Equals("Teacher", StringComparison.OrdinalIgnoreCase)
                    ? (int)LoginRoleEnum.Teacher
                    : role.Equals("Student", StringComparison.OrdinalIgnoreCase)
                        ? (int)LoginRoleEnum.Student
                        : 0;

                if (roleTypeId > 0)
                {
                    try
                    {
                        var perms = await _roleManagementRepository.GetRoleManagementListByRoleTypeAsync(roleTypeId);
                        if (perms?.RoleDetails != null)
                        {
                            foreach (var detail in perms.RoleDetails.Where(d => !d.IsAdd && !d.IsEdit && !d.IsDelete))
                            {
                                restrictedScreens.Add(detail.ScreenId);
                            }
                        }
                    }
                    catch
                    {
                        // Ignore permission lookup errors for chatbot context
                    }
                }
            }

            return new ChatBotUserContext
            {
                IsAuthenticated = User.Identity?.IsAuthenticated == true,
                Role = role,
                UserName = userName,
                CurrentPage = currentPage?.Trim(),
                RestrictedScreenIds = restrictedScreens
            };
        }
    }
}
