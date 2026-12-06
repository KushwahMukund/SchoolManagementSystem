using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace SchoolManagementSystem2.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IResultRepository _resultRepository;
        private readonly IAverageResultRepository _averageResultRepository;
        private readonly ITeacherRepository _teacherRepository;
        private readonly IDirectChatRepository _chatRepository;
        private readonly IStudentRepository? _studentRepository;
        private readonly ITeacherAttendenceRepository? _teacherAttendenceRepository;
        private readonly IDashboardRepository? _dashboardRepository;

        public HomeController(
            ILogger<HomeController> logger,
            IResultRepository resultRepository,
            IAverageResultRepository averageResultRepository,
            ITeacherRepository teacherRepository,
            IDirectChatRepository directChatRepository,
            IStudentRepository? studentRepository = null,
            ITeacherAttendenceRepository? teacherAttendenceRepository = null,
            IDashboardRepository? dashboardRepository = null)
        {
            _logger = logger;
            _resultRepository = resultRepository;
            _averageResultRepository = averageResultRepository;
            _teacherRepository = teacherRepository;
            _chatRepository = directChatRepository;
            _studentRepository = studentRepository;
            _teacherAttendenceRepository = teacherAttendenceRepository;
            _dashboardRepository = dashboardRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? examType = null)
        {
            bool hasSession = HttpContext?.Features?.Get<ISessionFeature>() != null;

            if (hasSession && User.Identity?.IsAuthenticated == true && string.IsNullOrEmpty(HttpContext!.Session.GetString("RoleType")))
            {
                var role = User.FindFirst("RoleType")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "Admin";
                var name = User.Identity?.Name ?? "Administrator";
                HttpContext.Session.SetString("RoleType", role);
                HttpContext.Session.SetString("UserId", name);
                HttpContext.Session.SetString("Image", role);
            }

            int selectedExamType = examType.HasValue && (examType.Value == 0 || Enum.IsDefined(typeof(ExamTypeEnum), examType.Value))
                ? examType.Value
                : (int)ExamTypeEnum.Quarterly;

            var resultDetails = new ResultDetails
            {
                Result = new List<Result>(),
                Teachers = new List<Teacher>(),
                SelectedExamType = selectedExamType,
                Dashboard = new AdminDashboardViewModel()
            };

            try
            {
                resultDetails.Result = await _resultRepository.GetOverallResultsByExamTypeAsync(selectedExamType) ?? new List<Result>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load overall student results for exam type {ExamType}.", selectedExamType);
                resultDetails.Result = new List<Result>();
            }

            try
            {
                resultDetails.Teachers = await _teacherRepository.GetTeachersAsync() ?? new List<Teacher>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load teachers for dashboard.");
                resultDetails.Teachers = new List<Teacher>();
            }

            await PopulateDashboardAsync(resultDetails, hasSession);

            ViewBag.SelectedMenu = "Home";
            return View(resultDetails);
        }

        private async Task PopulateDashboardAsync(ResultDetails resultDetails, bool hasSession)
        {
            var dashboard = resultDetails.Dashboard;

            int sessionTotalStudents = hasSession ? (HttpContext.Session.GetInt32("TotalStudent") ?? 0) : 0;
            int sessionNewAdmissions = hasSession ? (HttpContext.Session.GetInt32("TotalNewStudent") ?? 0) : 0;
            int sessionPresentTeachers = hasSession ? (HttpContext.Session.GetInt32("PresentTeacher") ?? 0) : 0;
            int sessionAbsentTeachers = hasSession ? (HttpContext.Session.GetInt32("AbsentTeacher") ?? 0) : 0;

            dashboard.Summary = new DashboardSummaryCards
            {
                TotalStudents = sessionTotalStudents,
                NewAdmissions = sessionNewAdmissions,
                PresentTeachers = sessionPresentTeachers,
                AbsentTeachers = sessionAbsentTeachers
            };

            if (_studentRepository != null)
            {
                try
                {
                    var studentsTask = _studentRepository.GetStudentNameAsync();
                    var newAdmissionsTask = _studentRepository.GetTotalNewStudentAsync();
                    await Task.WhenAll(studentsTask, newAdmissionsTask);

                    if (studentsTask.Result != null)
                    {
                        dashboard.Summary.TotalStudents = studentsTask.Result.Count;
                        if (hasSession)
                        {
                            HttpContext.Session.SetInt32("TotalStudent", dashboard.Summary.TotalStudents);
                        }
                    }

                    if (newAdmissionsTask.Result != null)
                    {
                        dashboard.Summary.NewAdmissions = newAdmissionsTask.Result.Count;
                        if (hasSession)
                        {
                            HttpContext.Session.SetInt32("TotalNewStudent", dashboard.Summary.NewAdmissions);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to load live student counts for dashboard.");
                }
            }

            if (_teacherAttendenceRepository != null)
            {
                try
                {
                    var presentTask = _teacherAttendenceRepository.GetPresentTeachersAsync();
                    var absentTask = _teacherAttendenceRepository.GetAbsentTeachersAsync();
                    await Task.WhenAll(presentTask, absentTask);

                    if (presentTask.Result != null)
                    {
                        dashboard.Summary.PresentTeachers = presentTask.Result.Count;
                        if (hasSession)
                        {
                            HttpContext.Session.SetInt32("PresentTeacher", dashboard.Summary.PresentTeachers);
                        }
                    }

                    if (absentTask.Result != null)
                    {
                        dashboard.Summary.AbsentTeachers = absentTask.Result.Count;
                        if (hasSession)
                        {
                            HttpContext.Session.SetInt32("AbsentTeacher", dashboard.Summary.AbsentTeachers);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to load live teacher attendance counts for dashboard.");
                }
            }

            if (_dashboardRepository != null)
            {
                try
                {
                    var attendanceTask = _dashboardRepository.GetTodayStudentAttendanceAsync();
                    var activitiesTask = _dashboardRepository.GetRecentActivitiesAsync(4);
                    var eventsTask = _dashboardRepository.GetUpcomingEventsAsync(4);

                    await Task.WhenAll(attendanceTask, activitiesTask, eventsTask);

                    dashboard.Attendance = attendanceTask.Result ?? new AttendanceOverview();
                    dashboard.RecentActivities = activitiesTask.Result ?? new List<DashboardActivityItem>();
                    dashboard.UpcomingEvents = eventsTask.Result ?? new List<DashboardEventItem>();
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to load dashboard attendance/activity/event widgets.");
                }
            }

            dashboard.ClassResults = BuildClassResultSummaries(resultDetails.Result);

            int academicYear = resultDetails.Result != null && resultDetails.Result.Any(r => r.Year > 0)
                ? resultDetails.Result.Where(r => r.Year > 0).Max(r => r.Year)
                : DateTime.Now.Year;
            dashboard.AcademicYearLabel = AdminDashboardViewModel.FormatAcademicYear(academicYear);
        }

        private static List<ClassResultSummary> BuildClassResultSummaries(List<Result>? results)
        {
            if (results == null || results.Count == 0)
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
                .OrderBy(c => GetClassSortOrder(c.ClassName))
                .ThenBy(c => c.ClassName, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static int GetClassSortOrder(string className)
        {
            if (string.IsNullOrWhiteSpace(className))
            {
                return int.MaxValue;
            }

            var digitMatch = Regex.Match(className, @"\d+");
            if (digitMatch.Success && int.TryParse(digitMatch.Value, out int numericClass))
            {
                return numericClass;
            }

            var normalized = className.Trim().ToLowerInvariant();
            return normalized switch
            {
                "first" or "i" => 1,
                "second" or "ii" => 2,
                "third" or "iii" => 3,
                "fourth" or "iv" => 4,
                "fifth" or "v" => 5,
                "sixth" or "vi" => 6,
                "seventh" or "vii" => 7,
                "eighth" or "viii" => 8,
                "ninth" or "nineth" or "ix" => 9,
                "tenth" or "x" => 10,
                "eleventh" or "xi" => 11,
                "twelfth" or "twelveth" or "xii" => 12,
                _ => int.MaxValue
            };
        }

        [HttpGet]
        public async Task<JsonResult> GetGraphData()
        {
            var resultDetails = new ResultDetails
            {
                AverageResult = new AverageResult()
            };

            try
            {
                resultDetails.AverageResult = await _averageResultRepository.GetAverageResultAsync() ?? new AverageResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load average results graph data.");
            }

            return Json(resultDetails);
        }

        [HttpGet]
        public async Task<PartialViewResult> GetTopperResult(int topperResult, int? examType = null)
        {
            var result = new List<Result>();
            try
            {
                result = await _resultRepository.GetStudentResultDetailByExamTypeAsync(topperResult, examType) ?? new List<Result>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get result details for student {StudentId} and exam type {ExamType}", topperResult, examType);
            }
            return PartialView("~/Views/Shared/_TopperMarksheet.cshtml", result);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
