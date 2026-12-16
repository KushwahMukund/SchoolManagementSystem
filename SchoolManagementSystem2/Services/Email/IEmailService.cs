using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Services.Email
{
    public record EmailSendResult(bool Success, bool SentViaSmtp, string? ErrorMessage = null, int SentCount = 0);

    public interface IEmailService
    {
        Task<EmailSendResult> SendOtpEmailAsync(string toEmail, string otp);
        Task<EmailSendResult> SendBroadcastEmailAsync(IEnumerable<string> recipientEmails, BroadCast broadCast);
    }
}
