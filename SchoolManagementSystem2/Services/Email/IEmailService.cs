namespace SchoolManagementSystem2.Services.Email
{
    public record EmailSendResult(bool Success, bool SentViaSmtp, string? ErrorMessage = null);

    public interface IEmailService
    {
        Task<EmailSendResult> SendOtpEmailAsync(string toEmail, string otp);
    }
}
