namespace SchoolManagementSystem2.Models
{
    public class AdminDashboardViewModel
    {
        public DashboardSummaryCards Summary { get; set; } = new();
        public AttendanceOverview Attendance { get; set; } = new();
        public List<ClassResultSummary> ClassResults { get; set; } = new();
        public string AcademicYearLabel { get; set; } = FormatAcademicYear(DateTime.Now.Year);
        public List<DashboardActivityItem> RecentActivities { get; set; } = new();
        public List<DashboardEventItem> UpcomingEvents { get; set; } = new();

        public static string FormatAcademicYear(int startYear)
        {
            if (startYear <= 0)
            {
                startYear = DateTime.Now.Year;
            }
            int endYearTwoDigits = (startYear + 1) % 100;
            return $"{startYear}-{endYearTwoDigits:D2}";
        }
    }

    public class DashboardSummaryCards
    {
        public int TotalStudents { get; set; }
        public int NewAdmissions { get; set; }
        public int PresentTeachers { get; set; }
        public int AbsentTeachers { get; set; }
    }

    public class AttendanceOverview
    {
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
        public int OnLeaveCount { get; set; }
        public int TotalMarked => PresentCount + AbsentCount + OnLeaveCount;
        public int AttendancePercentage => TotalMarked > 0
            ? (int)Math.Round(PresentCount * 100.0 / TotalMarked)
            : 0;
        public bool HasTodayAttendance => TotalMarked > 0;
    }

    public class ClassResultSummary
    {
        public string ClassName { get; set; } = string.Empty;
        public double AveragePercentage { get; set; }
        public int StudentCount { get; set; }
    }

    public class DashboardActivityItem
    {
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string IconClass { get; set; } = "fas fa-circle";
        public string IconColorClass { get; set; } = "text-primary";
        public DateTime SortDate { get; set; }
    }

    public class DashboardEventItem
    {
        public string Title { get; set; } = string.Empty;
        public string DateLabel { get; set; } = string.Empty;
        public string IconClass { get; set; } = "far fa-calendar-alt";
        public string IconColorClass { get; set; } = "text-primary";
        public DateTime EventDate { get; set; }
    }
}
