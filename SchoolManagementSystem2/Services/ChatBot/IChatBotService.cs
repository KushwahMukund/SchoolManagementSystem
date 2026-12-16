using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Services.ChatBot
{
    public interface IChatBotService
    {
        Task<ChatBotResponse> GetReplyAsync(string message, ChatBotUserContext context);
        List<string> GetStarterSuggestions(ChatBotUserContext context);
    }
}
