using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using System.Text.RegularExpressions;

namespace SchoolManagementSystem2.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IResultRepository _resultRepository;
        private readonly IAverageResultRepository _averageResultRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly ITeacherAttendenceRepository _teacherAttendenceRepository;
        private readonly IDashboardRepository _dashboardRepository;
        private readonly ILogger<DashboardController>? _logger;

        public DashboardController(
            IResultRepository resultRepository,
            IAverageResultRepository averageResultRepository,
            IStudentRepository studentRepository,
            ITeacherAttendenceRepository teacherAttendenceRepository,
            IDashboardRepository dashboardRepository,
            ILogger<DashboardController>? logger = null)
        {
            _resultRepository = resultRepository;
            _averageResultRepository = averageResultRepository;
            _studentRepository = studentRepository;
            _teacherAttendenceRepository = teacherAttendenceRepository;
            _dashboardRepository = dashboardRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboard([FromQuery] int? examType = null)
        {
            int selectedExamType = examType.HasValue && (examType.Value == 0 || Enum.IsDefined(typeof(ExamTypeEnum), examType.Value))
                ? examType.Value
                : (int)ExamTypeEnum.Quarterly;

            var results = new List<Result>();
            try
            {
                results = await _resultRepository.GetOverallResultsByExamTypeAsync(selectedExamType) ?? new List<Result>();
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Failed to load overall results for exam type {ExamType}", selectedExamType);
            }

            var students = await SafeCallAsync(() => _studentRepository.GetStudentNameAsync(), new List<Student>());
            var newStudents = await SafeCallAsync(() => _studentRepository.GetTotalNewStudentAsync(), new List<Student>());
            var presentTeachers = await SafeCallAsync(() => _teacherAttendenceRepository.GetPresentTeachersAsync(), new List<TeacherAttendence>());
            var absentTeachers = await SafeCallAsync(() => _teacherAttendenceRepository.GetAbsentTeachersAsync(), new List<TeacherAttendence>());
            var attendance = await SafeCallAsync(() => _dashboardRepository.GetTodayStudentAttendanceAsync(), new AttendanceOverview());
            var activities = await SafeCallAsync(() => _dashboardRepository.GetRecentActivitiesAsync(4), new List<DashboardActivityItem>());
            var events = await SafeCallAsync(() => _dashboardRepository.GetUpcomingEventsAsync(4), new List<DashboardEventItem>());

            int academicYear = results.Any(r => r.Year > 0)
                ? results.Where(r => r.Year > 0).Max(r => r.Year)
                : DateTime.Now.Year;

            var dashboard = new AdminDashboardViewModel
            {
                Summary = new DashboardSummaryCards
                {
                    TotalStudents = students.Count,
                    NewAdmissions = newStudents.Count,
                    PresentTeachers = presentTeachers.Count,
                    AbsentTeachers = absentTeachers.Count
                },
                Attendance = attendance,
                ClassResults = BuildClassResultSummaries(results),
                AcademicYearLabel = AdminDashboardViewModel.FormatAcademicYear(academicYear),
                RecentActivities = activities,
                UpcomingEvents = events
            };

            return Ok(new
            {
                SelectedExamType = selectedExamType,
                Dashboard = dashboard,
                Results = results
            });
        }

        [HttpGet("average-results")]
        public async Task<IActionResult> GetAverageResults()
        {
            var averageResult = await SafeCallAsync(() => _averageResultRepository.GetAverageResultAsync(), new AverageResult());
            return Ok(averageResult);
        }

        [HttpGet("topper-marksheet/{studentId:int}")]
        public async Task<IActionResult> GetTopperMarksheet(int studentId, [FromQuery] int? examType = null)
        {
            if (studentId <= 0)
            {
                return BadRequest(new { Message = "Student ID must be greater than zero." });
            }

            var marksheet = await SafeCallAsync(
                () => _resultRepository.GetStudentResultDetailByExamTypeAsync(studentId, examType),
                new List<Result>());
            return Ok(marksheet);
        }

        private async Task<T> SafeCallAsync<T>(Func<Task<T>> action, T fallback)
        {
            try
            {
                var result = await action();
                return result ?? fallback;
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Dashboard data lookup failed.");
                return fallback;
            }
        }

        private static List<ClassResultSummary> BuildClassResultSummaries(List<Result> results)
        {
            if (results.Count == 0)
            {
                return new List<ClassResultSummary>();
            }

            return results
                .Select(r => new
                {
                    ClassName = !string.IsNullOrWhiteSpace(r.Section)
                        ? r.Section.Trim()
                        : (!string.IsNullOrWhiteSpace(r.StandardLabel) ? r.StandardLabel.Trim() : "Class"),
                    r.Percentage
                })
                .GroupBy(x => x.ClassName, StringComparer.OrdinalIgnoreCase)
                .Select(g => new ClassResultSummary
                {
                    ClassName = g.Key,
                    AveragePercentage = Math.Round(g.Average(x => x.Percentage), 1),
                    StudentCount = g.Count()
                })
                .OrderBy(c =>
                {
                    var match = Regex.Match(c.ClassName, @"\d+");
                    return match.Success && int.TryParse(match.Value, out int n) ? n : int.MaxValue;
                })
                .ThenBy(c => c.ClassName, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
    }
}
