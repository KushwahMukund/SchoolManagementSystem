using SchoolManagementSystem2.Models;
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
            var settings = ReadSmtpSettings();
            if (!settings.IsConfigured)
            {
                _logger.LogInformation("SMTP is not configured. Generated password reset OTP for {Email}: {Otp}", toEmail, otp);
                return _environment.IsDevelopment()
                    ? new EmailSendResult(true, SentViaSmtp: false)
                    : new EmailSendResult(false, SentViaSmtp: false, ErrorMessage: "Email service is not configured.");
            }

            try
            {
                var safeSenderName = WebUtility.HtmlEncode(settings.SenderName);
                var safeOtp = WebUtility.HtmlEncode(otp);
                var htmlBody = BuildOtpEmailHtml(safeSenderName, safeOtp);
                var plainBody = $"Verify Your Email\n\nWe received a request to reset your password. Use the verification code below:\n\nYOUR VERIFICATION CODE: {otp}\nValid for 5 minutes.\n\nIf you did not request a password reset, please ignore this email. Your password will remain unchanged.\n\nThis is an automated email. Please do not reply.\n© {DateTime.UtcNow.Year} {settings.SenderName}";

                using var message = CreateMailMessage(settings, "Password Reset OTP", htmlBody, plainBody);
                message.To.Add(toEmail);

                using var client = CreateSmtpClient(settings);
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

        public async Task<EmailSendResult> SendBroadcastEmailAsync(IEnumerable<string> recipientEmails, BroadCast broadCast)
        {
            ArgumentNullException.ThrowIfNull(broadCast);

            var validRecipients = (recipientEmails ?? Enumerable.Empty<string>())
                .Select(email => email?.Trim())
                .Where(email => !string.IsNullOrWhiteSpace(email) && MailAddress.TryCreate(email, out _))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (validRecipients.Count == 0)
            {
                return new EmailSendResult(true, SentViaSmtp: false);
            }

            var settings = ReadSmtpSettings();
            if (!settings.IsConfigured)
            {
                _logger.LogInformation(
                    "SMTP is not configured. Skipping broadcast email delivery to {Count} recipient(s): {Message}",
                    validRecipients.Count,
                    broadCast.Message);
                return _environment.IsDevelopment()
                    ? new EmailSendResult(true, SentViaSmtp: false)
                    : new EmailSendResult(false, SentViaSmtp: false, ErrorMessage: "Email service is not configured.");
            }

            try
            {
                var priorityLabel = broadCast.MessagePriorityTypeDescription;
                var audienceLabel = BuildAudienceLabel(broadCast);
                var safeSenderName = WebUtility.HtmlEncode(settings.SenderName);
                var htmlBody = BuildBroadcastEmailHtml(safeSenderName, broadCast, priorityLabel, audienceLabel);
                var plainBody =
                    $"{settings.SenderName} - School Broadcast Announcement\n\n" +
                    $"Priority: {priorityLabel}\n" +
                    $"Audience: {audienceLabel}\n" +
                    $"Active Dates: {broadCast.MessageStartDate} - {broadCast.MessageEndDate}\n\n" +
                    $"Message:\n{broadCast.Message}\n\n" +
                    $"This is an automated broadcast email. Please do not reply.\n© {DateTime.UtcNow.Year} {settings.SenderName}";

                var subject = $"[{priorityLabel} Priority] School Broadcast Announcement";

                int sentCount = 0;
                var failedErrors = new List<string>();

                using var client = CreateSmtpClient(settings);
                foreach (var recipientEmail in validRecipients)
                {
                    try
                    {
                        using var message = CreateMailMessage(settings, subject, htmlBody, plainBody);
                        message.To.Add(recipientEmail!);
                        await client.SendMailAsync(message);
                        sentCount++;
                    }
                    catch (SmtpException ex)
                    {
                        _logger.LogWarning(ex, "Failed to send broadcast email to {Email}. StatusCode: {StatusCode}", recipientEmail, ex.StatusCode);
                        failedErrors.Add($"{recipientEmail}: {ex.GetBaseException().Message}");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to send broadcast email to {Email}.", recipientEmail);
                        failedErrors.Add($"{recipientEmail}: {ex.GetBaseException().Message}");
                    }
                }

                if (sentCount > 0)
                {
                    _logger.LogInformation(
                        "Broadcast email sent to {SentCount}/{TotalCount} recipient(s) (Audience: {Audience}).",
                        sentCount,
                        validRecipients.Count,
                        audienceLabel);

                    string? partialWarning = failedErrors.Count > 0 && _environment.IsDevelopment()
                        ? $"{failedErrors.Count} recipient(s) failed ({failedErrors[0]})."
                        : null;

                    return new EmailSendResult(true, SentViaSmtp: true, ErrorMessage: partialWarning, SentCount: sentCount);
                }

                var firstError = failedErrors.FirstOrDefault() ?? "Failed to send broadcast email.";
                var errorDetail = _environment.IsDevelopment()
                    ? $"Failed to send broadcast email: {firstError}"
                    : "Failed to send broadcast email.";
                return new EmailSendResult(false, SentViaSmtp: false, ErrorMessage: errorDetail, SentCount: 0);
            }
            catch (SmtpException ex)
            {
                _logger.LogError(ex, "Failed to send broadcast email. StatusCode: {StatusCode}", ex.StatusCode);
                var detail = _environment.IsDevelopment()
                    ? $"Failed to send broadcast email ({ex.StatusCode}): {ex.GetBaseException().Message}"
                    : "Failed to send broadcast email.";
                return new EmailSendResult(false, SentViaSmtp: false, ErrorMessage: detail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send broadcast email.");
                var detail = _environment.IsDevelopment()
                    ? $"Failed to send broadcast email: {ex.GetBaseException().Message}"
                    : "Failed to send broadcast email.";
                return new EmailSendResult(false, SentViaSmtp: false, ErrorMessage: detail);
            }
        }

        private SmtpSettings ReadSmtpSettings()
        {
            var section = _configuration.GetSection("EmailSettings");
            var smtpServer = section["SmtpServer"]?.Trim() ?? string.Empty;
            var senderEmail = section["SenderEmail"]?.Trim() ?? string.Empty;
            var senderName = section["SenderName"]?.Trim();
            if (string.IsNullOrWhiteSpace(senderName))
            {
                senderName = "School Management System";
            }

            var username = section["Username"]?.Trim() ?? string.Empty;
            var password = section["Password"];
            int port = int.TryParse(section["Port"], out int parsedPort) && parsedPort > 0 ? parsedPort : 587;
            bool enableSsl = !bool.TryParse(section["EnableSsl"], out bool parsedSsl) || parsedSsl;

            return new SmtpSettings(smtpServer, senderEmail, senderName, username, password, port, enableSsl);
        }

        private static MailMessage CreateMailMessage(SmtpSettings settings, string subject, string htmlBody, string plainBody)
        {
            var message = new MailMessage
            {
                From = new MailAddress(settings.SenderEmail, settings.SenderName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true,
                BodyEncoding = Encoding.UTF8,
                SubjectEncoding = Encoding.UTF8
            };

            message.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(plainBody, Encoding.UTF8, MediaTypeNames.Text.Plain));
            message.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(htmlBody, Encoding.UTF8, MediaTypeNames.Text.Html));
            return message;
        }

        private static SmtpClient CreateSmtpClient(SmtpSettings settings)
        {
            var client = new SmtpClient(settings.SmtpServer, settings.Port)
            {
                EnableSsl = settings.EnableSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Timeout = 15000
            };

            if (!string.IsNullOrWhiteSpace(settings.Username))
            {
                var normalizedPassword = NormalizePassword(settings.SmtpServer, settings.Password);
                client.Credentials = new NetworkCredential(settings.Username, normalizedPassword);
            }

            return client;
        }

        private static string BuildAudienceLabel(BroadCast broadCast)
        {
            if (broadCast.IsTeacher && broadCast.IsStudent) return "Teachers & Students";
            if (broadCast.IsTeacher) return "Teachers";
            if (broadCast.IsStudent) return "Students";
            return "All";
        }

        private static string BuildBroadcastEmailHtml(string safeSenderName, BroadCast broadCast, string priorityLabel, string audienceLabel)
        {
            var year = DateTime.UtcNow.Year;
            var safeMessage = WebUtility.HtmlEncode(broadCast.Message ?? string.Empty).Replace("\n", "<br />");
            var safePriority = WebUtility.HtmlEncode(priorityLabel);
            var safeAudience = WebUtility.HtmlEncode(audienceLabel);
            var safeDates = WebUtility.HtmlEncode($"{broadCast.MessageStartDate} - {broadCast.MessageEndDate}");
            var priorityBadgeColor = broadCast.Priority == 1 ? "#dc2626" : broadCast.Priority == 2 ? "#d97706" : "#4b5563";

            return $@"<!DOCTYPE html>
<html lang=""en"">
<head>
  <meta charset=""utf-8"" />
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
  <title>School Broadcast Announcement</title>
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
                  <td style=""width:40px;height:40px;border-radius:50%;background-color:#1d63ed;text-align:center;vertical-align:middle;color:#ffffff;font-size:20px;line-height:40px;"">&#128227;</td>
                  <td style=""padding-left:12px;vertical-align:middle;"">
                    <div style=""font-size:15px;font-weight:700;color:#111827;"">{safeSenderName}</div>
                    <div style=""font-size:12px;color:#6b7280;"">Broadcast Announcement</div>
                  </td>
                </tr>
              </table>
            </td>
          </tr>
          <tr>
            <td style=""padding:26px 32px;"">
              <div style=""margin-bottom:16px;"">
                <span style=""display:inline-block;padding:4px 10px;border-radius:999px;background-color:{priorityBadgeColor};color:#ffffff;font-size:11px;font-weight:700;text-transform:uppercase;"">{safePriority} Priority</span>
                <span style=""display:inline-block;margin-left:8px;font-size:12px;color:#6b7280;"">Audience: {safeAudience}</span>
              </div>
              <div style=""background-color:#f8fafc;border:1px solid #e2e8f0;border-radius:10px;padding:18px;font-size:15px;line-height:1.6;color:#111827;margin-bottom:18px;"">
                {safeMessage}
              </div>
              <div style=""font-size:12px;color:#6b7280;"">
                Valid From: <strong>{safeDates}</strong>
              </div>
            </td>
          </tr>
          <tr>
            <td style=""padding:16px 28px 22px 28px;border-top:1px solid #e5e7eb;text-align:center;"">
              <p style=""margin:0 0 4px 0;font-size:12px;color:#6b7280;"">
                This is an automated broadcast email. Please do not reply.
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
                      Valid for 2 minutes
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

        private sealed record SmtpSettings(
            string SmtpServer,
            string SenderEmail,
            string SenderName,
            string Username,
            string? Password,
            int Port,
            bool EnableSsl)
        {
            public bool IsConfigured => !string.IsNullOrWhiteSpace(SmtpServer) && !string.IsNullOrWhiteSpace(SenderEmail);
        }
    }
}
