using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.SignalR;

namespace SchoolManagementSystem2.Hubs
{
    public class ChatHub:Hub
    {
        public async Task SendMessage(string user, string message)
        {
            await Clients.Caller.SendAsync("ReceiveMessage", user, message);
        }
    }
}
