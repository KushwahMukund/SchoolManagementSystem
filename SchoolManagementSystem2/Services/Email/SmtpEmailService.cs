using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;

namespace SchoolManagementSystem2.Services.Email
{
    public class SmtpEmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<SmtpEmailService> _logger;

        public SmtpEmailService(
            IConfiguration configuration,
            IWebHostEnvironment environment,
            ILogger<SmtpEmailService> logger)
        {
            _configuration = configuration;
            _environment = environment;
            _logger = logger;
        }

        public async Task<EmailSendResult> SendOtpEmailAsync(string toEmail, string otp)
        {
            var section = _configuration.GetSection("EmailSettings");
            var smtpServer = section["SmtpServer"]?.Trim();
            var senderEmail = section["SenderEmail"]?.Trim();
            var senderName = section["SenderName"]?.Trim() ?? "School Management System";
            var username = section["Username"]?.Trim();
            var password = section["Password"];
            int port = int.TryParse(section["Port"], out int parsedPort) && parsedPort > 0 ? parsedPort : 587;
            bool enableSsl = !bool.TryParse(section["EnableSsl"], out bool parsedSsl) || parsedSsl;

            if (string.IsNullOrWhiteSpace(smtpServer) || string.IsNullOrWhiteSpace(senderEmail))
            {
                _logger.LogInformation("SMTP is not configured. Generated password reset OTP for {Email}: {Otp}", toEmail, otp);
                if (_environment.IsDevelopment())
                {
                    return new EmailSendResult(true, SentViaSmtp: false);
                }

                return new EmailSendResult(false, SentViaSmtp: false, ErrorMessage: "Email service is not configured.");
            }

            try
            {
                var safeSenderName = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(senderName) ? "School Management System" : senderName);
                var safeOtp = WebUtility.HtmlEncode(otp);
                var htmlBody = BuildOtpEmailHtml(safeSenderName, safeOtp);
                var plainBody = $"Verify Your Email\n\nWe received a request to reset your password. Use the verification code below:\n\nYOUR VERIFICATION CODE: {otp}\nValid for 5 minutes.\n\nIf you did not request a password reset, please ignore this email. Your password will remain unchanged.\n\nThis is an automated email. Please do not reply.\n© {DateTime.UtcNow.Year} {senderName}";

                using var message = new MailMessage
                {
                    From = new MailAddress(senderEmail, senderName),
                    Subject = "Password Reset OTP",
                    Body = htmlBody,
                    IsBodyHtml = true,
                    BodyEncoding = Encoding.UTF8,
                    SubjectEncoding = Encoding.UTF8
                };
                message.To.Add(toEmail);
                message.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(plainBody, Encoding.UTF8, MediaTypeNames.Text.Plain));
                message.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(htmlBody, Encoding.UTF8, MediaTypeNames.Text.Html));

                using var client = new SmtpClient(smtpServer, port)
                {
                    EnableSsl = enableSsl,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Timeout = 15000
                };

                if (!string.IsNullOrWhiteSpace(username))
                {
                    var normalizedPassword = NormalizePassword(smtpServer, password);
                    client.Credentials = new NetworkCredential(username, normalizedPassword);
                }

                await client.SendMailAsync(message);
                _logger.LogInformation("Password reset OTP email sent to {Email}.", toEmail);
                return new EmailSendResult(true, SentViaSmtp: true);
            }
            catch (SmtpException ex)
            {
                _logger.LogError(ex, "Failed to send OTP email to {Email}. StatusCode: {StatusCode}", toEmail, ex.StatusCode);
                var baseMessage = ex.GetBaseException().Message;
                var detail = _environment.IsDevelopment()
                    ? $"Failed to send OTP email ({ex.StatusCode}): {baseMessage}. If using Gmail, verify 2-Step Verification is enabled and EmailSettings:Password is a 16-character Google App Password (not your regular Gmail password)."
                    : "Failed to send OTP email. Please try again later.";
                return new EmailSendResult(false, SentViaSmtp: false, ErrorMessage: detail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send OTP email to {Email}.", toEmail);
                var detail = _environment.IsDevelopment()
                    ? $"Failed to send OTP email: {ex.GetBaseException().Message}"
                    : "Failed to send OTP email. Please try again later.";
                return new EmailSendResult(false, SentViaSmtp: false, ErrorMessage: detail);
            }
        }

        private static string BuildOtpEmailHtml(string safeSenderName, string safeOtp)
        {
            var year = DateTime.UtcNow.Year;
            return $@"<!DOCTYPE html>
<html lang=""en"">
<head>
  <meta charset=""utf-8"" />
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
  <title>Password Reset OTP</title>
</head>
<body style=""margin:0;padding:0;background-color:#f4f6fb;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif;color:#1f2937;"">
  <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#f4f6fb;padding:24px 12px;"">
    <tr>
      <td align=""center"">
        <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""max-width:580px;background-color:#ffffff;border:1px solid #e5e7eb;border-radius:12px;overflow:hidden;"">
          <tr>
            <td style=""padding:24px 28px 16px 28px;border-bottom:1px solid #f0f2f5;"">
              <table role=""presentation"" cellpadding=""0"" cellspacing=""0"">
                <tr>
                  <td style=""width:40px;height:40px;border-radius:50%;background-color:#1d63ed;text-align:center;vertical-align:middle;color:#ffffff;font-size:20px;line-height:40px;"">&#127891;</td>
                  <td style=""padding-left:12px;vertical-align:middle;"">
                    <div style=""font-size:15px;font-weight:700;color:#111827;"">{safeSenderName}</div>
                    <div style=""font-size:12px;color:#6b7280;"">Password Reset Verification</div>
                  </td>
                </tr>
              </table>
            </td>
          </tr>
          <tr>
            <td style=""padding:28px 32px 24px 32px;text-align:center;"">
              <h1 style=""margin:0 0 10px 0;font-size:22px;font-weight:700;color:#111827;"">Verify Your Email</h1>
              <p style=""margin:0 0 22px 0;font-size:14px;line-height:1.5;color:#4b5563;"">
                We received a request to reset your password. Use the verification code below.
              </p>
              <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#f1f5fb;border-radius:10px;margin:0 auto 22px auto;"">
                <tr>
                  <td style=""padding:22px 16px;text-align:center;"">
                    <div style=""font-size:11px;font-weight:700;letter-spacing:1px;text-transform:uppercase;color:#4b5563;margin-bottom:8px;"">
                      YOUR VERIFICATION CODE
                    </div>
                    <div style=""font-size:34px;font-weight:700;letter-spacing:6px;color:#1d63ed;line-height:1.2;margin:6px 0;"">
                      {safeOtp}
                    </div>
                    <div style=""font-size:12px;color:#6b7280;margin-top:8px;"">
                      Valid for 5 minutes
                    </div>
                  </td>
                </tr>
              </table>
              <p style=""margin:0;font-size:13px;line-height:1.5;color:#4b5563;"">
                If you did not request a password reset, please ignore this email. Your password will remain unchanged.
              </p>
            </td>
          </tr>
          <tr>
            <td style=""padding:16px 28px 22px 28px;border-top:1px solid #e5e7eb;text-align:center;"">
              <p style=""margin:0 0 4px 0;font-size:12px;color:#6b7280;"">
                This is an automated email. Please do not reply.
              </p>
              <p style=""margin:0;font-size:12px;color:#9ca3af;"">
                &copy; {year} {safeSenderName}
              </p>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>";
        }

        private static string NormalizePassword(string smtpServer, string? password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return string.Empty;
            }

            // Google displays 16-character App Passwords in 4 space-separated groups (e.g. "abcd efgh ijkl mnop").
            if (smtpServer.Contains("gmail.com", StringComparison.OrdinalIgnoreCase) &&
                System.Text.RegularExpressions.Regex.IsMatch(password.Trim(), @"^[a-z]{4}( [a-z]{4}){3}$"))
            {
                return password.Replace(" ", string.Empty);
            }

            return password;
        }
    }
}
