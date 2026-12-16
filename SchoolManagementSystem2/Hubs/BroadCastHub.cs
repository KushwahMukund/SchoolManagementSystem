using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace SchoolManagementSystem2.Hubs
{
    [Authorize]
    public class BroadCastHub : Hub
    {
        public static string GetRoleGroupName(string role) => $"Role_{role.Trim()}";

        public override async Task OnConnectedAsync()
        {
            var role = ResolveUserRole(Context.User);
            if (!string.IsNullOrWhiteSpace(role))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, GetRoleGroupName(role));
            }

            await base.OnConnectedAsync();
        }

        public static string? ResolveUserRole(ClaimsPrincipal? user)
        {
            if (user?.Identity?.IsAuthenticated != true)
            {
                return null;
            }

            var role = user.FindFirst("RoleType")?.Value
                       ?? user.FindFirst(ClaimTypes.Role)?.Value;

            if (!string.IsNullOrWhiteSpace(role))
            {
                return role.Trim();
            }

            if (user.IsInRole("Admin")) return "Admin";
            if (user.IsInRole("Teacher")) return "Teacher";
            if (user.IsInRole("Student")) return "Student";

            return null;
        }
    }
}
