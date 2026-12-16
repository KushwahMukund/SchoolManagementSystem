using Dapper;
using Microsoft.AspNetCore.SignalR;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Hubs;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Email;

namespace SchoolManagementSystem2.Services.BroadCastNotification
{
    public class BroadCastNotificationService : IBroadCastNotificationService
    {
        private readonly IHubContext<BroadCastHub> _hubContext;
        private readonly ITeacherRepository _teacherRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IEmailService _emailService;
        private readonly DbContext? _dbContext;
        private readonly ILogger<BroadCastNotificationService>? _logger;

        public BroadCastNotificationService(
            IHubContext<BroadCastHub> hubContext,
            ITeacherRepository teacherRepository,
            IStudentRepository studentRepository,
            IEmailService emailService,
            DbContext? dbContext = null,
            ILogger<BroadCastNotificationService>? logger = null)
        {
            _hubContext = hubContext;
            _teacherRepository = teacherRepository;
            _studentRepository = studentRepository;
            _emailService = emailService;
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<BroadCastNotificationResult> NotifyBroadCastAsync(
            BroadCast broadCast,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(broadCast);

            bool signalRSent = await SendSignalRAsync(broadCast, cancellationToken);

            if (!broadCast.IsTeacher && !broadCast.IsStudent)
            {
                return new BroadCastNotificationResult(signalRSent, 0, false);
            }

            var recipients = await CollectRecipientEmailsAsync(broadCast);
            if (recipients.Count == 0)
            {
                return new BroadCastNotificationResult(signalRSent, 0, false);
            }

            try
            {
                var emailResult = await _emailService.SendBroadcastEmailAsync(recipients, broadCast);
                int deliveredCount = emailResult.SentCount > 0 ? emailResult.SentCount : recipients.Count;
                return new BroadCastNotificationResult(
                    signalRSent,
                    deliveredCount,
                    emailResult.Success,
                    emailResult.ErrorMessage);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Unexpected error sending broadcast email notifications.");
                return new BroadCastNotificationResult(
                    signalRSent,
                    recipients.Count,
                    false,
                    ex.GetBaseException().Message);
            }
        }

        private async Task<bool> SendSignalRAsync(BroadCast broadCast, CancellationToken cancellationToken)
        {
            var groups = new List<string> { BroadCastHub.GetRoleGroupName("Admin") };
            if (broadCast.IsTeacher)
            {
                groups.Add(BroadCastHub.GetRoleGroupName("Teacher"));
            }
            if (broadCast.IsStudent)
            {
                groups.Add(BroadCastHub.GetRoleGroupName("Student"));
            }

            var payload = new
            {
                broadCastId = broadCast.BroadCastId,
                message = broadCast.Message ?? string.Empty,
                priority = broadCast.Priority,
                priorityLabel = broadCast.MessagePriorityTypeDescription,
                isTeacher = broadCast.IsTeacher,
                isStudent = broadCast.IsStudent,
                startDate = broadCast.MessageStartDate,
                endDate = broadCast.MessageEndDate,
                completeTime = string.IsNullOrWhiteSpace(broadCast.CompleteTime) ? "Just now" : broadCast.CompleteTime
            };

            try
            {
                await _hubContext.Clients.Groups(groups).SendAsync("ReceiveBroadCast", payload, cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Failed to push SignalR broadcast notification.");
                return false;
            }
        }

        private async Task<List<string>> CollectRecipientEmailsAsync(BroadCast broadCast)
        {
            var emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (broadCast.IsTeacher)
            {
                var teacherEmails = await GetTeacherEmailsAsync();
                foreach (var email in teacherEmails)
                {
                    emails.Add(email);
                }
            }

            if (broadCast.IsStudent)
            {
                var studentEmails = await GetStudentEmailsAsync();
                foreach (var email in studentEmails)
                {
                    emails.Add(email);
                }
            }

            return emails.ToList();
        }

        private async Task<List<string>> GetTeacherEmailsAsync()
        {
            try
            {
                var teachers = await _teacherRepository.GetTeachersAsync();
                var emails = ExtractEmails(teachers?.Select(t => t.Email));
                if (emails.Count > 0)
                {
                    return emails;
                }

                var pagedTeachers = await _teacherRepository.GetTeacherListAsync(1, 1000);
                emails = ExtractEmails(pagedTeachers?.Results?.Select(t => t.Email));
                if (emails.Count > 0)
                {
                    return emails;
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Failed to fetch teacher emails from repository.");
            }

            return await QueryEmailsFromTableAsync("tblTeacher");
        }

        private async Task<List<string>> GetStudentEmailsAsync()
        {
            try
            {
                var pagedStudents = await _studentRepository.GetStudentListAsync(1, 1000, 1);
                var emails = ExtractEmails(pagedStudents?.Results?.Select(s => s.Email));
                if (emails.Count > 0)
                {
                    return emails;
                }

                var students = await _studentRepository.GetStudentNameAsync();
                emails = ExtractEmails(students?.Select(s => s.Email));
                if (emails.Count > 0)
                {
                    return emails;
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Failed to fetch student emails from repository.");
            }

            return await QueryEmailsFromTableAsync("tblStudent");
        }

        private async Task<List<string>> QueryEmailsFromTableAsync(string tableName)
        {
            if (_dbContext == null)
            {
                return new List<string>();
            }

            if (tableName != "tblTeacher" && tableName != "tblStudent")
            {
                return new List<string>();
            }

            try
            {
                using var conn = _dbContext.CreateConnection();
                var sql = $@"
                    SELECT DISTINCT LTRIM(RTRIM(Email))
                    FROM {tableName}
                    WHERE ISNULL(IsDelete, 0) = 0
                      AND NULLIF(LTRIM(RTRIM(Email)), '') IS NOT NULL;";
                var rows = await conn.QueryAsync<string>(sql);
                return ExtractEmails(rows);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Failed fallback email query on {Table}.", tableName);
                return new List<string>();
            }
        }

        private static List<string> ExtractEmails(IEnumerable<string?>? rawEmails)
        {
            if (rawEmails == null)
            {
                return new List<string>();
            }

            return rawEmails
                .Select(e => e?.Trim())
                .Where(e => !string.IsNullOrWhiteSpace(e))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Cast<string>()
                .ToList();
        }
    }
}
