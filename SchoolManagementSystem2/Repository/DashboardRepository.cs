using AutoMapper;
using Dapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Models;
using System.Data;

namespace SchoolManagementSystem2.Repository
{
    public class DashboardRepository : BaseRepository, IDashboardRepository
    {
        public DashboardRepository(DbContext dbContext, IMapper? mapper = null)
            : base(dbContext, mapper)
        {
        }

        public async Task<AttendanceOverview> GetTodayStudentAttendanceAsync()
        {
            const string sql = @"
                IF OBJECT_ID('tblAttendence', 'U') IS NOT NULL
                BEGIN
                    IF COL_LENGTH('tblAttendence', 'Date') IS NOT NULL
                    BEGIN
                        SELECT
                            ISNULL(SUM(CASE WHEN Status = 1 THEN 1 ELSE 0 END), 0) AS PresentCount,
                            ISNULL(SUM(CASE WHEN Status = 0 THEN 1 ELSE 0 END), 0) AS AbsentCount
                        FROM tblAttendence
                        WHERE ISNULL(IsDelete, 0) = 0
                          AND CAST(Date AS DATE) = CAST(GETDATE() AS DATE);
                    END
                    ELSE IF COL_LENGTH('tblAttendence', 'CreatedDate') IS NOT NULL
                    BEGIN
                        SELECT
                            ISNULL(SUM(CASE WHEN Status = 1 THEN 1 ELSE 0 END), 0) AS PresentCount,
                            ISNULL(SUM(CASE WHEN Status = 0 THEN 1 ELSE 0 END), 0) AS AbsentCount
                        FROM tblAttendence
                        WHERE ISNULL(IsDelete, 0) = 0
                          AND CAST(CreatedDate AS DATE) = CAST(GETDATE() AS DATE);
                    END
                    ELSE
                    BEGIN
                        SELECT 0 AS PresentCount, 0 AS AbsentCount;
                    END
                END
                ELSE
                BEGIN
                    SELECT 0 AS PresentCount, 0 AS AbsentCount;
                END";

            try
            {
                await using var connection = DbContext.CreateConnection();
                await connection.OpenAsync();
                var row = await connection.QueryFirstOrDefaultAsync<AttendanceRow>(sql, commandType: CommandType.Text);
                return new AttendanceOverview
                {
                    PresentCount = row?.PresentCount ?? 0,
                    AbsentCount = row?.AbsentCount ?? 0,
                    OnLeaveCount = 0
                };
            }
            catch
            {
                return new AttendanceOverview();
            }
        }

        public async Task<List<DashboardActivityItem>> GetRecentActivitiesAsync(int maxItems = 4)
        {
            var activities = new List<DashboardActivityItem>();

            try
            {
                await using var connection = DbContext.CreateConnection();
                await connection.OpenAsync();

                const string studentSql = @"
                    IF OBJECT_ID('tblStudent', 'U') IS NOT NULL
                    BEGIN
                        SELECT TOP 2
                            Name,
                            COALESCE(AdmissionDate, DateOfJoining, CreatedDate, GETDATE()) AS ActivityDate
                        FROM tblStudent
                        WHERE ISNULL(IsDelete, 0) = 0
                        ORDER BY StudentId DESC;
                    END";

                var students = (await connection.QueryAsync<StudentActivityRow>(studentSql, commandType: CommandType.Text)).ToList();
                foreach (var s in students)
                {
                    string subtitle = string.IsNullOrWhiteSpace(s.Name)
                        ? "Student registered"
                        : $"{s.Name} registered";

                    activities.Add(new DashboardActivityItem
                    {
                        Title = "New admission",
                        Subtitle = subtitle,
                        IconClass = "fas fa-user-plus",
                        IconColorClass = "text-success",
                        SortDate = s.ActivityDate ?? DateTime.Now
                    });
                }

                const string attendanceSql = @"
                    IF OBJECT_ID('tblAttendence', 'U') IS NOT NULL
                    BEGIN
                        IF COL_LENGTH('tblAttendence', 'Date') IS NOT NULL
                        BEGIN
                            SELECT TOP 1
                                COALESCE(MAX(ModifiedDate), MAX(CreatedDate), MAX(Date)) AS ActivityDate,
                                COUNT(*) AS RecordCount
                            FROM tblAttendence
                            WHERE ISNULL(IsDelete, 0) = 0
                            GROUP BY CAST(Date AS DATE)
                            ORDER BY CAST(Date AS DATE) DESC;
                        END
                    END";

                var latestAttendance = await connection.QueryFirstOrDefaultAsync<AttendanceActivityRow>(attendanceSql, commandType: CommandType.Text);
                if (latestAttendance != null && latestAttendance.RecordCount > 0)
                {
                    var dateText = latestAttendance.ActivityDate.HasValue
                        ? $"Attendance updated ({latestAttendance.ActivityDate.Value:dd MMM})"
                        : "Attendance updated";
                    activities.Add(new DashboardActivityItem
                    {
                        Title = "Attendance",
                        Subtitle = dateText,
                        IconClass = "far fa-calendar-check",
                        IconColorClass = "text-primary",
                        SortDate = latestAttendance.ActivityDate ?? DateTime.Now
                    });
                }

                const string resultSql = @"
                    IF OBJECT_ID('tblResult', 'U') IS NOT NULL AND OBJECT_ID('tblExam', 'U') IS NOT NULL
                    BEGIN
                        SELECT TOP 1
                            e.Name AS ExamName,
                            COALESCE(MAX(r.ModifiedDate), MAX(r.CreatedDate), GETDATE()) AS ActivityDate
                        FROM tblResult r
                        INNER JOIN tblExam e ON r.ExamId = e.ExamId
                        WHERE ISNULL(r.IsDelete, 0) = 0 AND ISNULL(e.IsDelete, 0) = 0
                        GROUP BY e.ExamId, e.Name
                        ORDER BY MAX(r.ResultId) DESC;
                    END";

                var latestResult = await connection.QueryFirstOrDefaultAsync<ResultActivityRow>(resultSql, commandType: CommandType.Text);
                if (latestResult != null)
                {
                    activities.Add(new DashboardActivityItem
                    {
                        Title = "Results published",
                        Subtitle = string.IsNullOrWhiteSpace(latestResult.ExamName)
                            ? "Exam results updated"
                            : $"{latestResult.ExamName} results updated",
                        IconClass = "fas fa-chart-bar",
                        IconColorClass = "text-info",
                        SortDate = latestResult.ActivityDate ?? DateTime.Now
                    });
                }
            }
            catch
            {
                // Return whichever activity items succeeded cleanly
            }

            return activities
                .OrderByDescending(a => a.SortDate)
                .Take(Math.Max(1, maxItems))
                .ToList();
        }

        public async Task<List<DashboardEventItem>> GetUpcomingEventsAsync(int maxItems = 4)
        {
            var events = new List<DashboardEventItem>();

            try
            {
                await using var connection = DbContext.CreateConnection();
                await connection.OpenAsync();

                const string examSql = @"
                    IF OBJECT_ID('tblExam', 'U') IS NOT NULL
                    BEGIN
                        SELECT TOP 3
                            Name,
                            Date
                        FROM tblExam
                        WHERE ISNULL(IsDelete, 0) = 0
                          AND Date IS NOT NULL
                          AND CAST(Date AS DATE) >= CAST(GETDATE() AS DATE)
                        ORDER BY Date ASC;
                    END";

                var upcomingExams = (await connection.QueryAsync<ExamEventRow>(examSql, commandType: CommandType.Text)).ToList();
                foreach (var exam in upcomingExams)
                {
                    if (!exam.Date.HasValue || string.IsNullOrWhiteSpace(exam.Name))
                    {
                        continue;
                    }

                    events.Add(new DashboardEventItem
                    {
                        Title = exam.Name.Trim(),
                        DateLabel = exam.Date.Value.ToString("dd MMMM"),
                        IconClass = "fas fa-book-open",
                        IconColorClass = "text-warning",
                        EventDate = exam.Date.Value
                    });
                }

                const string broadcastSql = @"
                    IF OBJECT_ID('tblBroadCast', 'U') IS NOT NULL
                    BEGIN
                        SELECT TOP 3
                            Message,
                            COALESCE(StartDate, EndDate) AS EventDate
                        FROM tblBroadCast
                        WHERE ISNULL(IsDelete, 0) = 0
                          AND COALESCE(EndDate, StartDate) IS NOT NULL
                          AND CAST(COALESCE(EndDate, StartDate) AS DATE) >= CAST(GETDATE() AS DATE)
                        ORDER BY COALESCE(StartDate, EndDate) ASC;
                    END";

                var broadcasts = (await connection.QueryAsync<BroadcastEventRow>(broadcastSql, commandType: CommandType.Text)).ToList();
                foreach (var bc in broadcasts)
                {
                    if (!bc.EventDate.HasValue || string.IsNullOrWhiteSpace(bc.Message))
                    {
                        continue;
                    }

                    string title = bc.Message.Trim();
                    if (title.Length > 48)
                    {
                        title = title[..45].TrimEnd() + "...";
                    }

                    events.Add(new DashboardEventItem
                    {
                        Title = title,
                        DateLabel = bc.EventDate.Value.ToString("dd MMMM"),
                        IconClass = "fas fa-users",
                        IconColorClass = "text-primary",
                        EventDate = bc.EventDate.Value
                    });
                }
            }
            catch
            {
                // Return whichever event items succeeded cleanly
            }

            return events
                .OrderBy(e => e.EventDate)
                .Take(Math.Max(1, maxItems))
                .ToList();
        }

        private sealed class AttendanceRow
        {
            public int PresentCount { get; set; }
            public int AbsentCount { get; set; }
        }

        private sealed class StudentActivityRow
        {
            public string? Name { get; set; }
            public DateTime? ActivityDate { get; set; }
        }

        private sealed class AttendanceActivityRow
        {
            public DateTime? ActivityDate { get; set; }
            public int RecordCount { get; set; }
        }

        private sealed class ResultActivityRow
        {
            public string? ExamName { get; set; }
            public DateTime? ActivityDate { get; set; }
        }

        private sealed class ExamEventRow
        {
            public string? Name { get; set; }
            public DateTime? Date { get; set; }
        }

        private sealed class BroadcastEventRow
        {
            public string? Message { get; set; }
            public DateTime? EventDate { get; set; }
        }
    }
}
