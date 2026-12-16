namespace SchoolManagementSystem2.Models
{
    public class ChatBotRequest
    {
        public string Message { get; set; } = string.Empty;
        public string? CurrentPage { get; set; }
    }

    public class ChatBotActionLink
    {
        public string Label { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string IconClass { get; set; } = "fas fa-arrow-right";
    }

    public class ChatBotResponse
    {
        public string Reply { get; set; } = string.Empty;
        public string Category { get; set; } = "General";
        public List<ChatBotActionLink> Actions { get; set; } = new();
        public List<string> SuggestedQuestions { get; set; } = new();
    }

    public class ChatBotUserContext
    {
        public bool IsAuthenticated { get; set; } = true;
        public string Role { get; set; } = "Admin";
        public string UserName { get; set; } = "User";
        public string? CurrentPage { get; set; }
        public HashSet<int> RestrictedScreenIds { get; set; } = new();

        public bool IsAdmin => string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);
        public bool IsTeacher => string.Equals(Role, "Teacher", StringComparison.OrdinalIgnoreCase);
        public bool IsStudent => string.Equals(Role, "Student", StringComparison.OrdinalIgnoreCase);

        public bool CanAccessScreen(RoleManagementEnum screen)
        {
            return IsAdmin || !RestrictedScreenIds.Contains((int)screen);
        }
    }
}
