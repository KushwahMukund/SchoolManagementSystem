using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using SchoolManagementSystem2.Controllers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.ChatBot;
using System.Reflection;
using System.Security.Claims;
using Xunit;

namespace SchoolManagementSystem.Tests
{
    public class ChatBotTests
    {
        private readonly Mock<IStudentRepository> _studentRepo = new();
        private readonly Mock<ITeacherRepository> _teacherRepo = new();
        private readonly Mock<ISubjectRepository> _subjectRepo = new();
        private readonly Mock<IClassRoomRepository> _classRoomRepo = new();
        private readonly Mock<IExamRepository> _examRepo = new();
        private readonly Mock<ITimeTableRepository> _timeTableRepo = new();
        private readonly Mock<IIssueRepository> _issueRepo = new();
        private readonly Mock<IBroadCastRepository> _broadCastRepo = new();
        private readonly Mock<ITeacherAttendenceRepository> _teacherAttRepo = new();
        private readonly Mock<IDashboardRepository> _dashboardRepo = new();

        private ChatBotService CreateService()
        {
            return new ChatBotService(
                _studentRepo.Object,
                _teacherRepo.Object,
                _subjectRepo.Object,
                _classRoomRepo.Object,
                _examRepo.Object,
                _timeTableRepo.Object,
                _issueRepo.Object,
                _broadCastRepo.Object,
                _teacherAttRepo.Object,
                _dashboardRepo.Object,
                Mock.Of<ILogger<ChatBotService>>());
        }

        private static ChatBotUserContext AdminContext() => new()
        {
            IsAuthenticated = true,
            Role = "Admin",
            UserName = "Administrator"
        };

        [Fact]
        public async Task GetReplyAsync_AttendanceQuestion_ReturnsAttendanceStepsAndLinks()
        {
            var service = CreateService();

            var response = await service.GetReplyAsync("How do I mark student attendance?", AdminContext());

            Assert.Equal("Attendance", response.Category);
            Assert.Contains("Student Class", response.Reply);
            Assert.Contains(response.Actions, a => a.Url == "/Attendence/Create");
        }

        [Fact]
        public async Task GetReplyAsync_FindStudent_QueriesRepositoryAndReturnsMatches()
        {
            _studentRepo
                .Setup(r => r.GetStudentListAsync(1, 5, 0, "Aarav"))
                .ReturnsAsync(new PagedResult<Student>
                {
                    TotalRecords = 1,
                    Results = new List<Student>
                    {
                        new() { StudentId = 10, Name = "Aarav Sharma", Class = "Class 10", Section = "A", RollNumber = "12" }
                    }
                });

            var service = CreateService();
            var response = await service.GetReplyAsync("find student Aarav", AdminContext());

            Assert.Equal("Students", response.Category);
            Assert.Contains("Aarav Sharma", response.Reply);
            Assert.Contains(response.Actions, a => a.Url == "/Student/Index?search=Aarav");
        }

        [Fact]
        public async Task GetReplyAsync_SummaryStats_CombinesLiveCounts()
        {
            _studentRepo.Setup(r => r.GetStudentNameAsync()).ReturnsAsync(new List<Student> { new(), new() });
            _studentRepo.Setup(r => r.GetTotalNewStudentAsync()).ReturnsAsync(new List<Student> { new() });
            _dashboardRepo.Setup(r => r.GetTodayStudentAttendanceAsync()).ReturnsAsync(new AttendanceOverview
            {
                PresentCount = 18,
                AbsentCount = 2,
                OnLeaveCount = 0
            });
            _teacherAttRepo.Setup(r => r.GetPresentTeachersAsync()).ReturnsAsync(new List<TeacherAttendence> { new() });
            _teacherAttRepo.Setup(r => r.GetAbsentTeachersAsync()).ReturnsAsync(new List<TeacherAttendence>());

            var service = CreateService();
            var response = await service.GetReplyAsync("Today's attendance summary", AdminContext());

            Assert.Equal("Dashboard", response.Category);
            Assert.Contains("Total Students: 2", response.Reply);
            Assert.Contains("90%", response.Reply);
        }

        [Fact]
        public async Task GetReplyAsync_OpenIssues_ReturnsIssuesAndCreateAction()
        {
            _issueRepo
                .Setup(r => r.GetIssueListAsync(1, 5))
                .ReturnsAsync(new PagedResult<Issue>
                {
                    TotalRecords = 1,
                    Results = new List<Issue>
                    {
                        new() { IssueId = 3, StudentId = 7, Name = "Riya", Type = "Transport", Details = "Bus route change", IsResolved = false }
                    }
                });

            var service = CreateService();
            var response = await service.GetReplyAsync("Show open issues", AdminContext());

            Assert.Equal("Issues", response.Category);
            Assert.Contains("Transport", response.Reply);
            Assert.Contains(response.Actions, a => a.Url == "/Issue/Index");
        }

        [Fact]
        public async Task GetReplyAsync_RepositoryFailure_FallsBackGracefully()
        {
            _studentRepo
                .Setup(r => r.GetStudentListAsync(1, 5, 0, "Maya"))
                .ThrowsAsync(new InvalidOperationException("DB offline"));

            var service = CreateService();
            var response = await service.GetReplyAsync("find student Maya", AdminContext());

            Assert.Equal("Students", response.Category);
            Assert.Contains("Maya", response.Reply);
            Assert.Contains(response.Actions, a => a.Url.StartsWith("/Student/Index"));
        }

        [Fact]
        public async Task GetReplyAsync_RestrictedScreen_FiltersActionLinksForTeacher()
        {
            var service = CreateService();
            var teacherContext = new ChatBotUserContext
            {
                IsAuthenticated = true,
                Role = "Teacher",
                UserName = "Priya",
                RestrictedScreenIds = new HashSet<int> { (int)RoleManagementEnum.Student }
            };

            var response = await service.GetReplyAsync("How do I add a student?", teacherContext);

            Assert.DoesNotContain(response.Actions, a => a.Url.StartsWith("/Student/"));
        }

        [Fact]
        public async Task GetReplyAsync_RolePermissions_HidesAdminLinkForNonAdmin()
        {
            var service = CreateService();
            var studentContext = new ChatBotUserContext
            {
                IsAuthenticated = true,
                Role = "Student",
                UserName = "Karan"
            };

            var response = await service.GetReplyAsync("I see access denied permissions error", studentContext);

            Assert.Equal("Roles & Permissions", response.Category);
            Assert.DoesNotContain(response.Actions, a => a.Url == "/RoleManagement/Create");
        }

        [Fact]
        public async Task ChatBotController_Ask_ReturnsJsonResponseAndHasAntiForgery()
        {
            var mockService = new Mock<IChatBotService>();
            mockService
                .Setup(s => s.GetReplyAsync("help", It.IsAny<ChatBotUserContext>()))
                .ReturnsAsync(new ChatBotResponse { Category = "General", Reply = "Hello!" });

            var controller = new ChatBotController(mockService.Object, Mock.Of<ILogger<ChatBotController>>());
            var httpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, "Admin"),
                    new Claim(ClaimTypes.Role, "Admin")
                }, "TestAuth"))
            };
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };

            var result = await controller.Ask(new ChatBotRequest { Message = "help", CurrentPage = "/Home/Index" });

            var json = Assert.IsType<JsonResult>(result);
            var payload = Assert.IsType<ChatBotResponse>(json.Value);
            Assert.Equal("Hello!", payload.Reply);

            var askMethod = typeof(ChatBotController).GetMethod(nameof(ChatBotController.Ask));
            Assert.NotNull(askMethod!.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
        }
    }
}
