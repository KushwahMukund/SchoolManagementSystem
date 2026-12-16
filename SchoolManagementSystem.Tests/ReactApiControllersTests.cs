using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Moq;
using SchoolManagementSystem2.API.Controllers;
using SchoolManagementSystem2.API.Models;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.BroadCastNotification;
using SchoolManagementSystem2.Services.ChatBot;
using SchoolManagementSystem2.Services.Security;
using System.Reflection;
using System.Security.Claims;
using Xunit;
using ApiBroadCastsController = SchoolManagementSystem2.API.Controllers.BroadCastsController;
using ApiChatBotController = SchoolManagementSystem2.API.Controllers.ChatBotController;
using ApiRoleManagementController = SchoolManagementSystem2.API.Controllers.RoleManagementController;

namespace SchoolManagementSystem.Tests
{
    public class ReactApiControllersTests
    {
        [Theory]
        [InlineData(typeof(StudentsController))]
        [InlineData(typeof(TeachersController))]
        [InlineData(typeof(SubjectsController))]
        [InlineData(typeof(ClassRoomsController))]
        [InlineData(typeof(ClassRoomStudentsController))]
        [InlineData(typeof(AttendanceController))]
        [InlineData(typeof(TeacherAttendanceController))]
        [InlineData(typeof(ExamsController))]
        [InlineData(typeof(ResultsController))]
        [InlineData(typeof(TimeTablesController))]
        [InlineData(typeof(IssuesController))]
        [InlineData(typeof(ApiBroadCastsController))]
        [InlineData(typeof(ApiRoleManagementController))]
        [InlineData(typeof(DashboardController))]
        [InlineData(typeof(ApiChatBotController))]
        public void ApiControllers_MustHaveAuthorizeAttribute(Type controllerType)
        {
            var attr = controllerType.GetCustomAttribute<AuthorizeAttribute>(inherit: true);
            Assert.NotNull(attr);
        }

        [Fact]
        public async Task AuthController_Login_ValidAdmin_ReturnsJwtAndUser()
        {
            var loginRepo = new Mock<ILoginRepository>();
            var roleRepo = new Mock<IRoleManagementRepository>();
            var hasher = new PasswordHasherService();
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AdminUser:Email"] = "Admin@gmail.com",
                    ["AdminUser:Password"] = "Admin123",
                    ["JwtSettings:Key"] = "TestSecretKeyForSchoolManagementSystem2_1234567890!",
                    ["JwtSettings:Issuer"] = "TestIssuer",
                    ["JwtSettings:Audience"] = "TestAudience"
                })
                .Build();

            var controller = new AuthController(
                loginRepo.Object,
                roleRepo.Object,
                hasher,
                config,
                memoryCache: new MemoryCache(new MemoryCacheOptions()));

            var result = await controller.Login(new LoginRequestDto
            {
                Email = "Admin@gmail.com",
                Password = "Admin123",
                Role = (int)LoginRoleEnum.Admin
            });

            var ok = Assert.IsType<OkObjectResult>(result);
            var payload = Assert.IsType<LoginResponseDto>(ok.Value);
            Assert.False(string.IsNullOrWhiteSpace(payload.Token));
            Assert.Equal("Admin", payload.User.Role);
        }

        [Fact]
        public async Task AuthController_Login_InvalidCredentials_ReturnsUnauthorized()
        {
            var loginRepo = new Mock<ILoginRepository>();
            var roleRepo = new Mock<IRoleManagementRepository>();
            var config = new ConfigurationBuilder().Build();

            var controller = new AuthController(
                loginRepo.Object,
                roleRepo.Object,
                new PasswordHasherService(),
                config);

            var result = await controller.Login(new LoginRequestDto
            {
                Email = "Admin@gmail.com",
                Password = "WrongPassword",
                Role = (int)LoginRoleEnum.Admin
            });

            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task TeachersController_CreateTeacher_DuplicateEmployeeId_ReturnsConflict()
        {
            var repo = new Mock<ITeacherRepository>();
            var teacher = new Teacher
            {
                Name = "Jane",
                Email = "jane@school.test",
                EmployeeId = "EMP-01",
                Sex = "Female",
                EmploymentType = "Full-Time",
                Status = "Active",
                Address = "Street 1",
                Phone = "9999999999",
                DateOfBirth = new DateTime(1990, 1, 1)
            };
            repo.Setup(r => r.InsertUpdateTeacherAsync(teacher)).ReturnsAsync(2);

            var controller = new TeachersController(repo.Object);
            var result = await controller.CreateTeacher(teacher);

            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task SubjectsController_CreateSubject_DuplicateCode_ReturnsConflict()
        {
            var repo = new Mock<ISubjectRepository>();
            var subject = new Subject
            {
                SubjectCode = "MTH101",
                Name = "Mathematics",
                Grade = 10,
                SubjectType = "Core",
                Status = "Active",
                Description = "Core Maths"
            };
            repo.Setup(r => r.InsertUpdateSubjectAsync(subject)).ReturnsAsync(-2);

            var controller = new SubjectsController(repo.Object);
            var result = await controller.CreateSubject(subject);

            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task BroadCastsController_CreateBroadCast_SavesAndNotifies()
        {
            var repo = new Mock<IBroadCastRepository>();
            var notifier = new Mock<IBroadCastNotificationService>();
            var bc = new BroadCast
            {
                Message = "Sports Day",
                Priority = 1,
                IsTeacher = true,
                IsStudent = true,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1)
            };

            repo.Setup(r => r.InsertUpdateBroadCastAsync(It.IsAny<BroadCast>())).ReturnsAsync(15);
            notifier.Setup(n => n.NotifyBroadCastAsync(It.IsAny<BroadCast>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new BroadCastNotificationResult(true, 10, true));

            var controller = new ApiBroadCastsController(repo.Object, notifier.Object);
            var result = await controller.CreateBroadCast(bc);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(15, bc.BroadCastId);
            notifier.Verify(n => n.NotifyBroadCastAsync(bc, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task AttendanceController_SaveAttendance_UsesClaimTeacherIdAndSavesAll()
        {
            var attRepo = new Mock<IAttendenceRepository>();
            var crsRepo = new Mock<IClassRoomStudentRepository>();
            var controller = new AttendanceController(attRepo.Object, crsRepo.Object)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext
                    {
                        User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                        {
                            new Claim("EntityId", "7"),
                            new Claim(ClaimTypes.Role, "Teacher")
                        }, "Test"))
                    }
                }
            };

            var result = await controller.SaveAttendance(new AttendanceBulkRequestDto
            {
                ClassRoomId = 3,
                Students = new List<StudentAttendanceItemDto>
                {
                    new() { StudentId = 1, Status = true },
                    new() { StudentId = 2, Status = false }
                }
            });

            Assert.IsType<OkObjectResult>(result);
            attRepo.Verify(r => r.InsertUpdateAttendenceAsync(It.Is<Attendence>(a => a.TeacherId == 7 && a.ClassRoomId == 3)), Times.Exactly(2));
        }

        [Fact]
        public async Task DashboardController_GetDashboard_ReturnsSummaryAndAttendance()
        {
            var resRepo = new Mock<IResultRepository>();
            var avgRepo = new Mock<IAverageResultRepository>();
            var stuRepo = new Mock<IStudentRepository>();
            var tAttRepo = new Mock<ITeacherAttendenceRepository>();
            var dashRepo = new Mock<IDashboardRepository>();

            resRepo.Setup(r => r.GetOverallResultsByExamTypeAsync((int)ExamTypeEnum.Quarterly))
                .ReturnsAsync(new List<Result> { new() { Section = "Class 10", Percentage = 85 } });
            stuRepo.Setup(r => r.GetStudentNameAsync()).ReturnsAsync(new List<Student> { new(), new() });
            stuRepo.Setup(r => r.GetTotalNewStudentAsync()).ReturnsAsync(new List<Student> { new() });
            tAttRepo.Setup(r => r.GetPresentTeachersAsync()).ReturnsAsync(new List<TeacherAttendence> { new() });
            tAttRepo.Setup(r => r.GetAbsentTeachersAsync()).ReturnsAsync(new List<TeacherAttendence>());
            dashRepo.Setup(r => r.GetTodayStudentAttendanceAsync()).ReturnsAsync(new AttendanceOverview { PresentCount = 10, AbsentCount = 0 });
            dashRepo.Setup(r => r.GetRecentActivitiesAsync(4)).ReturnsAsync(new List<DashboardActivityItem>());
            dashRepo.Setup(r => r.GetUpcomingEventsAsync(4)).ReturnsAsync(new List<DashboardEventItem>());

            var controller = new DashboardController(
                resRepo.Object, avgRepo.Object, stuRepo.Object, tAttRepo.Object, dashRepo.Object);

            var result = await controller.GetDashboard();

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task ChatBotApiController_Ask_ReturnsOkResponse()
        {
            var chatBot = new Mock<IChatBotService>();
            chatBot.Setup(c => c.GetReplyAsync("help", It.IsAny<ChatBotUserContext>()))
                .ReturnsAsync(new ChatBotResponse { Category = "General", Reply = "Hi!" });

            var controller = new ApiChatBotController(chatBot.Object)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext
                    {
                        User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                        {
                            new Claim(ClaimTypes.Name, "Admin"),
                            new Claim(ClaimTypes.Role, "Admin")
                        }, "Test"))
                    }
                }
            };

            var result = await controller.Ask(new ChatBotRequest { Message = "help" });

            var ok = Assert.IsType<OkObjectResult>(result);
            var payload = Assert.IsType<ChatBotResponse>(ok.Value);
            Assert.Equal("Hi!", payload.Reply);
        }
    }
}
