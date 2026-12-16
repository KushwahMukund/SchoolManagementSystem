using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using SchoolManagementSystem2.Controllers;
using SchoolManagementSystem2.Hubs;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.BroadCastNotification;
using SchoolManagementSystem2.Services.Email;
using System.Security.Claims;
using Xunit;

namespace SchoolManagementSystem.Tests
{
    public class BroadCastNotificationTests
    {
        private readonly Mock<IHubContext<BroadCastHub>> _hubContext = new();
        private readonly Mock<IHubClients> _hubClients = new();
        private readonly Mock<IClientProxy> _clientProxy = new();
        private readonly Mock<ITeacherRepository> _teacherRepo = new();
        private readonly Mock<IStudentRepository> _studentRepo = new();
        private readonly Mock<IEmailService> _emailService = new();
        private IReadOnlyList<string>? _lastSignalRGroups;

        public BroadCastNotificationTests()
        {
            _hubContext.SetupGet(h => h.Clients).Returns(_hubClients.Object);
            _hubClients
                .Setup(c => c.Groups(It.IsAny<IReadOnlyList<string>>()))
                .Callback<IReadOnlyList<string>>(groups => _lastSignalRGroups = groups)
                .Returns(_clientProxy.Object);
            _clientProxy
                .Setup(p => p.SendCoreAsync("ReceiveBroadCast", It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
            _emailService
                .Setup(e => e.SendBroadcastEmailAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<BroadCast>()))
                .ReturnsAsync(new EmailSendResult(true, SentViaSmtp: true));
        }

        private BroadCastNotificationService CreateService()
        {
            return new BroadCastNotificationService(
                _hubContext.Object,
                _teacherRepo.Object,
                _studentRepo.Object,
                _emailService.Object,
                dbContext: null,
                logger: Mock.Of<ILogger<BroadCastNotificationService>>());
        }

        [Fact]
        public async Task NotifyBroadCastAsync_WhenBothTeacherAndStudentSelected_SendsSignalRAndEmailsToBoth()
        {
            _teacherRepo.Setup(r => r.GetTeachersAsync()).ReturnsAsync(new List<Teacher>
            {
                new() { TeacherId = 1, Name = "T1", Email = "teacher1@school.test" },
                new() { TeacherId = 2, Name = "T2", Email = "shared@school.test" }
            });
            _studentRepo.Setup(r => r.GetStudentListAsync(1, 1000, 1)).ReturnsAsync(new PagedResult<Student>
            {
                Results = new List<Student>
                {
                    new() { StudentId = 10, Name = "S1", Email = "student1@school.test" },
                    new() { StudentId = 11, Name = "S2", Email = "SHARED@school.test" }
                }
            });

            var bc = new BroadCast
            {
                BroadCastId = 0,
                Message = "Holiday tomorrow",
                Priority = 1,
                IsTeacher = true,
                IsStudent = true,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1)
            };

            IEnumerable<string>? capturedRecipients = null;
            _emailService
                .Setup(e => e.SendBroadcastEmailAsync(It.IsAny<IEnumerable<string>>(), bc))
                .Callback<IEnumerable<string>, BroadCast>((emails, _) => capturedRecipients = emails.ToList())
                .ReturnsAsync(new EmailSendResult(true, SentViaSmtp: true, SentCount: 3));

            var service = CreateService();
            var result = await service.NotifyBroadCastAsync(bc);

            Assert.True(result.SignalRSent);
            Assert.True(result.EmailSent);
            Assert.Equal(3, result.EmailRecipientCount);
            Assert.NotNull(_lastSignalRGroups);
            Assert.Contains("Role_Admin", _lastSignalRGroups!);
            Assert.Contains("Role_Teacher", _lastSignalRGroups!);
            Assert.Contains("Role_Student", _lastSignalRGroups!);
            Assert.NotNull(capturedRecipients);
            Assert.Contains("teacher1@school.test", capturedRecipients!, StringComparer.OrdinalIgnoreCase);
            Assert.Contains("student1@school.test", capturedRecipients!, StringComparer.OrdinalIgnoreCase);
            Assert.Contains("shared@school.test", capturedRecipients!, StringComparer.OrdinalIgnoreCase);
            _clientProxy.Verify(
                p => p.SendCoreAsync("ReceiveBroadCast", It.IsAny<object?[]>(), It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task NotifyBroadCastAsync_WhenOnlyTeacherSelected_TargetsOnlyTeachers()
        {
            _teacherRepo.Setup(r => r.GetTeachersAsync()).ReturnsAsync(new List<Teacher>
            {
                new() { TeacherId = 1, Name = "T1", Email = "teacher1@school.test" }
            });

            var bc = new BroadCast
            {
                Message = "Staff meeting at 3 PM",
                Priority = 2,
                IsTeacher = true,
                IsStudent = false,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today
            };

            var service = CreateService();
            var result = await service.NotifyBroadCastAsync(bc);

            Assert.True(result.SignalRSent);
            Assert.Equal(1, result.EmailRecipientCount);
            Assert.Contains("Role_Teacher", _lastSignalRGroups!);
            Assert.DoesNotContain("Role_Student", _lastSignalRGroups!);
            _studentRepo.Verify(r => r.GetStudentListAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task BroadCastController_Create_NewBroadCast_InvokesNotificationService()
        {
            var repo = new Mock<IBroadCastRepository>();
            var notifier = new Mock<IBroadCastNotificationService>();
            var bc = new BroadCast
            {
                BroadCastId = 0,
                Message = "Exam Notice",
                Priority = 1,
                IsTeacher = true,
                IsStudent = true,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(2)
            };

            repo.Setup(r => r.InsertUpdateBroadCastAsync(bc)).ReturnsAsync(42);
            notifier.Setup(n => n.NotifyBroadCastAsync(bc, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new BroadCastNotificationResult(true, 4, true));

            var controller = new BroadCastController(repo.Object, notifier.Object, Mock.Of<ILogger<BroadCastController>>());
            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());

            var actionResult = await controller.Create(bc);

            var redirect = Assert.IsType<RedirectToActionResult>(actionResult);
            Assert.Equal(nameof(BroadCastController.Index), redirect.ActionName);
            Assert.Equal(42, bc.BroadCastId);
            notifier.Verify(n => n.NotifyBroadCastAsync(bc, It.IsAny<CancellationToken>()), Times.Once);
            Assert.Contains("4 recipient(s)", controller.TempData["Messages"]?.ToString());
        }

        [Fact]
        public async Task BroadCastController_Create_ExistingBroadCast_DoesNotResendNotifications()
        {
            var repo = new Mock<IBroadCastRepository>();
            var notifier = new Mock<IBroadCastNotificationService>();
            var bc = new BroadCast
            {
                BroadCastId = 9,
                Message = "Updated Exam Notice",
                Priority = 2,
                IsTeacher = true,
                IsStudent = true,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(2)
            };

            repo.Setup(r => r.InsertUpdateBroadCastAsync(bc)).ReturnsAsync(1);

            var controller = new BroadCastController(repo.Object, notifier.Object);
            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());

            await controller.Create(bc);

            notifier.Verify(n => n.NotifyBroadCastAsync(It.IsAny<BroadCast>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public void BroadCastHub_ResolveUserRole_ReturnsRoleClaimForAuthenticatedUser()
        {
            var principal = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, "teacher@school.test"),
                new Claim("RoleType", "Teacher")
            }, "TestAuth"));

            Assert.Equal("Role_Teacher", BroadCastHub.GetRoleGroupName("Teacher"));
            Assert.Equal("Teacher", BroadCastHub.ResolveUserRole(principal));
        }

        [Fact]
        public async Task SmtpEmailService_SendBroadcastEmailAsync_EmptyRecipients_ReturnsSuccessWithoutSmtp()
        {
            var config = new ConfigurationBuilder().Build();
            var env = Mock.Of<IWebHostEnvironment>();
            var service = new SmtpEmailService(config, env, Mock.Of<ILogger<SmtpEmailService>>());

            var result = await service.SendBroadcastEmailAsync(new[] { "", "invalid-email" }, new BroadCast
            {
                Message = "Test",
                Priority = 1,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today
            });

            Assert.True(result.Success);
            Assert.False(result.SentViaSmtp);
        }
    }
}
