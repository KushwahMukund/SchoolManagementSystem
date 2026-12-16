using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Services.ChatBot;
using System.Security.Claims;

namespace SchoolManagementSystem2.Controllers
{
    [Authorize]
    public class ChatBotController : Controller
    {
        private readonly IChatBotService _chatBotService;
        private readonly ILogger<ChatBotController> _logger;

        public ChatBotController(
            IChatBotService chatBotService,
            ILogger<ChatBotController> logger)
        {
            _chatBotService = chatBotService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Suggestions(string? currentPage = null)
        {
            var context = BuildUserContext(currentPage);
            var suggestions = _chatBotService.GetStarterSuggestions(context);
            return Json(new
            {
                role = context.Role,
                userName = context.UserName,
                suggestions
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ask([FromBody] ChatBotRequest? request)
        {
            var message = (request?.Message ?? string.Empty).Trim();
            if (message.Length > 500)
            {
                message = message[..500];
            }

            var context = BuildUserContext(request?.CurrentPage);

            try
            {
                var response = await _chatBotService.GetReplyAsync(message, context);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error processing chatbot request.");
                return Json(new ChatBotResponse
                {
                    Category = "General",
                    Reply = "Sorry, something went wrong while looking up that solution. Please try again or visit the Issue page to report a problem.",
                    Actions = new List<ChatBotActionLink>
                    {
                        new() { Label = "Open Dashboard", Url = "/Home/Index", IconClass = "fas fa-tachometer-alt" }
                    },
                    SuggestedQuestions = _chatBotService.GetStarterSuggestions(context)
                });
            }
        }

        private ChatBotUserContext BuildUserContext(string? currentPage)
        {
            bool hasSession = HttpContext?.Features?.Get<ISessionFeature>() != null;
            var session = hasSession ? HttpContext?.Session : null;
            var user = HttpContext?.User ?? User;

            bool isAuthenticated = user?.Identity?.IsAuthenticated == true;
            var role = session?.GetString("RoleType")
                       ?? user?.FindFirst("RoleType")?.Value
                       ?? user?.FindFirst(ClaimTypes.Role)?.Value
                       ?? (user?.IsInRole("Admin") == true ? "Admin"
                          : user?.IsInRole("Teacher") == true ? "Teacher"
                          : user?.IsInRole("Student") == true ? "Student"
                          : "User");

            var userName = session?.GetString("UserId")
                           ?? user?.Identity?.Name
                           ?? role;

            var restrictedScreens = new HashSet<int>();
            if (session != null && !string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                foreach (RoleManagementEnum screen in Enum.GetValues(typeof(RoleManagementEnum)))
                {
                    var key = ((int)screen).ToString();
                    if (session.GetInt32(key) == 1)
                    {
                        restrictedScreens.Add((int)screen);
                    }
                }
            }

            return new ChatBotUserContext
            {
                IsAuthenticated = isAuthenticated,
                Role = role,
                UserName = userName,
                CurrentPage = currentPage?.Trim(),
                RestrictedScreenIds = restrictedScreens
            };
        }
    }
}
