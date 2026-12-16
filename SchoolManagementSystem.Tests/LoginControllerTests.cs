using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using SchoolManagementSystem2.Controllers;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Email;
using SchoolManagementSystem2.Services.Security;
using System.Diagnostics.CodeAnalysis;
using Xunit;

namespace SchoolManagementSystem.Tests
{
    public class LoginControllerTests
    {
        private readonly Mock<ILoginRepository> _mockLoginRepo = new();
        private readonly Mock<IStudentRepository> _mockStudentRepo = new();
        private readonly Mock<ITeacherAttendenceRepository> _mockTeacherAttRepo = new();
        private readonly Mock<IRoleManagementRepository> _mockRoleRepo = new();
        private readonly Mock<IPasswordHasherService> _mockHasher = new();
        private readonly Mock<IEmailService> _mockEmailService = new();
        private readonly Mock<ILogger<LoginController>> _mockLogger = new();

        private LoginController CreateController(InMemorySession? session = null)
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AdminUser:Email"] = "Admin@gmail.com",
                    ["AdminUser:Password"] = "Admin123"
                })
                .Build();

            var controller = new LoginController(
                _mockLoginRepo.Object,
                _mockStudentRepo.Object,
                _mockTeacherAttRepo.Object,
                _mockRoleRepo.Object,
                _mockHasher.Object,
                _mockLogger.Object,
                config,
                _mockEmailService.Object);

            var httpContext = new DefaultHttpContext();
            var testSession = session ?? new InMemorySession();
            httpContext.Features.Set<ISessionFeature>(new TestSessionFeature(testSession));
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };
            controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
            return controller;
        }

        [Fact]
        public void ForgotPassword_Get_WithResetTrue_ClearsSessionAndReturnsVerifyEmailStep()
        {
            var session = new InMemorySession();
            session.SetString("ForgotPassword_Otp", "123456");
            var controller = CreateController(session);

            var result = controller.ForgotPassword(reset: true);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ForgotPasswordViewModel>(viewResult.Model);
            Assert.Equal(ForgotPasswordStep.VerifyEmail, model.Step);
            Assert.False(session.TryGetValue("ForgotPassword_Otp", out _));
        }

        [Fact]
        public async Task SendOtp_ValidTeacherEmail_SendsOtpStoresInSessionAndRedirectsToForgotPassword()
        {
            var session = new InMemorySession();
            _mockLoginRepo.Setup(r => r.GetAdminByEmailAsync("teacher@school.com")).ReturnsAsync((AdminUserDbRecord?)null);
            _mockLoginRepo.Setup(r => r.GetTeacherByNameAsync("teacher@school.com"))
                .ReturnsAsync(new Teacher { TeacherId = 7, Email = "teacher@school.com", IsDelete = false });
            _mockLoginRepo.Setup(r => r.GetStudentByEmailAsync("teacher@school.com")).ReturnsAsync((Student?)null);

            string? sentOtp = null;
            _mockEmailService
                .Setup(e => e.SendOtpEmailAsync("teacher@school.com", It.IsAny<string>()))
                .Callback<string, string>((_, otp) => sentOtp = otp)
                .ReturnsAsync(new EmailSendResult(true, SentViaSmtp: true));

            var controller = CreateController(session);
            var result = await controller.SendOtp(new ForgotPasswordViewModel { Email = "  teacher@school.com  " });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(LoginController.ForgotPassword), redirect.ActionName);
            Assert.NotNull(sentOtp);
            Assert.Equal(6, sentOtp!.Length);
            Assert.Equal(sentOtp, session.GetString("ForgotPassword_Otp"));
            Assert.Equal("false", session.GetString("ForgotPassword_OtpVerified"));
            Assert.Equal("true", session.GetString("ForgotPassword_OtpJustSent"));
        }

        [Fact]
        public void ForgotPassword_Get_RightAfterSendOtpAndOnPageRefresh_TogglesResendButton()
        {
            var session = new InMemorySession();
            session.SetString("ForgotPassword_Email", "teacher@school.com");
            session.SetString("ForgotPassword_Otp", "123456");
            session.SetString("ForgotPassword_OtpExpiryTicks", DateTime.UtcNow.AddMinutes(5).Ticks.ToString());
            session.SetString("ForgotPassword_OtpVerified", "false");
            session.SetString("ForgotPassword_OtpJustSent", "true");

            var controller = CreateController(session);

            // Initial render after SendOtp redirect: hide Resend button, 5-minute timer active
            var initialResult = Assert.IsType<ViewResult>(controller.ForgotPassword());
            var initialModel = Assert.IsType<ForgotPasswordViewModel>(initialResult.Model);
            Assert.Equal(ForgotPasswordStep.VerifyOtp, initialModel.Step);
            Assert.True(initialModel.HideResendButton);
            Assert.InRange(initialModel.OtpRemainingSeconds, 290, 300);

            // Subsequent page refresh: show Resend button while keeping remaining timer
            var refreshResult = Assert.IsType<ViewResult>(controller.ForgotPassword());
            var refreshModel = Assert.IsType<ForgotPasswordViewModel>(refreshResult.Model);
            Assert.Equal(ForgotPasswordStep.VerifyOtp, refreshModel.Step);
            Assert.False(refreshModel.HideResendButton);
            Assert.InRange(refreshModel.OtpRemainingSeconds, 290, 300);
        }

        [Fact]
        public async Task SendOtp_UnknownEmail_ReturnsVerifyEmailStepWithError()
        {
            _mockLoginRepo.Setup(r => r.GetAdminByEmailAsync("nobody@school.com")).ReturnsAsync((AdminUserDbRecord?)null);
            _mockLoginRepo.Setup(r => r.GetTeacherByNameAsync("nobody@school.com")).ReturnsAsync((Teacher?)null);
            _mockLoginRepo.Setup(r => r.GetStudentByEmailAsync("nobody@school.com")).ReturnsAsync((Student?)null);

            var controller = CreateController();
            var result = await controller.SendOtp(new ForgotPasswordViewModel { Email = "nobody@school.com" });

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ForgotPasswordViewModel>(viewResult.Model);
            Assert.Equal(ForgotPasswordStep.VerifyEmail, model.Step);
            Assert.Equal("No active account found with that email address.", controller.TempData["Messages"]);
            _mockEmailService.Verify(e => e.SendOtpEmailAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task SendOtp_ConfiguredAdminNotInDb_ReturnsError()
        {
            _mockLoginRepo.Setup(r => r.GetAdminByEmailAsync("Admin@gmail.com")).ReturnsAsync((AdminUserDbRecord?)null);
            _mockLoginRepo.Setup(r => r.GetTeacherByNameAsync("Admin@gmail.com")).ReturnsAsync((Teacher?)null);
            _mockLoginRepo.Setup(r => r.GetStudentByEmailAsync("Admin@gmail.com")).ReturnsAsync((Student?)null);

            var controller = CreateController();
            var result = await controller.SendOtp(new ForgotPasswordViewModel { Email = "Admin@gmail.com" });

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ForgotPasswordViewModel>(viewResult.Model);
            Assert.Equal(ForgotPasswordStep.VerifyEmail, model.Step);
            Assert.Equal("This administrator account is configured via application settings and cannot be reset here.", controller.TempData["Messages"]);
        }

        [Fact]
        public void VerifyOtp_MatchingOtp_AdvancesToResetPasswordStep()
        {
            var session = new InMemorySession();
            session.SetString("ForgotPassword_Email", "student@school.com");
            session.SetString("ForgotPassword_Otp", "654321");
            session.SetString("ForgotPassword_OtpExpiryTicks", DateTime.UtcNow.AddMinutes(5).Ticks.ToString());
            session.SetInt32("ForgotPassword_OtpAttempts", 0);
            session.SetString("ForgotPassword_OtpVerified", "false");

            var controller = CreateController(session);
            var result = controller.VerifyOtp(new ForgotPasswordViewModel { Otp = "654321" });

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal("ForgotPassword", viewResult.ViewName);
            var model = Assert.IsType<ForgotPasswordViewModel>(viewResult.Model);
            Assert.Equal(ForgotPasswordStep.ResetPassword, model.Step);
            Assert.Equal("student@school.com", model.Email);
            Assert.Equal("true", session.GetString("ForgotPassword_OtpVerified"));
        }

        [Fact]
        public void VerifyOtp_WrongOtp_StaysOnVerifyOtpStepAndIncrementsAttempts()
        {
            var session = new InMemorySession();
            session.SetString("ForgotPassword_Email", "student@school.com");
            session.SetString("ForgotPassword_Otp", "654321");
            session.SetString("ForgotPassword_OtpExpiryTicks", DateTime.UtcNow.AddMinutes(5).Ticks.ToString());
            session.SetInt32("ForgotPassword_OtpAttempts", 0);
            session.SetString("ForgotPassword_OtpVerified", "false");

            var controller = CreateController(session);
            var result = controller.VerifyOtp(new ForgotPasswordViewModel { Otp = "000000" });

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ForgotPasswordViewModel>(viewResult.Model);
            Assert.Equal(ForgotPasswordStep.VerifyOtp, model.Step);
            Assert.Equal("Invalid OTP. Please check your email and try again.", controller.TempData["Messages"]);
            Assert.Equal(1, session.GetInt32("ForgotPassword_OtpAttempts"));
            Assert.Equal("false", session.GetString("ForgotPassword_OtpVerified"));
        }

        [Fact]
        public void VerifyOtp_ExpiredOtp_ResetsToVerifyEmailStep()
        {
            var session = new InMemorySession();
            session.SetString("ForgotPassword_Email", "student@school.com");
            session.SetString("ForgotPassword_Otp", "654321");
            session.SetString("ForgotPassword_OtpExpiryTicks", DateTime.UtcNow.AddMinutes(-1).Ticks.ToString());

            var controller = CreateController(session);
            var result = controller.VerifyOtp(new ForgotPasswordViewModel { Otp = "654321" });

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ForgotPasswordViewModel>(viewResult.Model);
            Assert.Equal(ForgotPasswordStep.VerifyEmail, model.Step);
            Assert.False(session.TryGetValue("ForgotPassword_Otp", out _));
        }

        [Fact]
        public async Task ResetPassword_WithoutVerifiedOtp_RejectsAndReturnsVerifyEmailStep()
        {
            var session = new InMemorySession();
            session.SetString("ForgotPassword_Email", "teacher@school.com");
            session.SetString("ForgotPassword_OtpVerified", "false");
            session.SetString("ForgotPassword_OtpExpiryTicks", DateTime.UtcNow.AddMinutes(5).Ticks.ToString());

            var controller = CreateController(session);
            var result = await controller.ResetPassword(new ForgotPasswordViewModel
            {
                Email = "teacher@school.com",
                NewPassword = "NewPassword123",
                ConfirmPassword = "NewPassword123"
            });

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ForgotPasswordViewModel>(viewResult.Model);
            Assert.Equal(ForgotPasswordStep.VerifyEmail, model.Step);
            _mockLoginRepo.Verify(r => r.UpdateTeacherPasswordAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task ResetPassword_AfterVerifiedOtp_UpdatesMatchingAccountAndRedirects()
        {
            var session = new InMemorySession();
            session.SetString("ForgotPassword_Email", "student@school.com");
            session.SetString("ForgotPassword_Otp", "654321");
            session.SetString("ForgotPassword_OtpVerified", "true");
            session.SetString("ForgotPassword_OtpExpiryTicks", DateTime.UtcNow.AddMinutes(5).Ticks.ToString());

            _mockLoginRepo.Setup(r => r.GetAdminByEmailAsync("student@school.com")).ReturnsAsync((AdminUserDbRecord?)null);
            _mockLoginRepo.Setup(r => r.GetTeacherByNameAsync("student@school.com")).ReturnsAsync((Teacher?)null);
            _mockLoginRepo.Setup(r => r.GetStudentByEmailAsync("student@school.com"))
                .ReturnsAsync(new Student { StudentId = 12, Email = "student@school.com", IsDelete = false });
            _mockHasher.Setup(h => h.HashPassword("StudentNew123")).Returns("$2a$11$studenthash");
            _mockLoginRepo.Setup(r => r.UpdateStudentPasswordAsync(12, "$2a$11$studenthash")).ReturnsAsync(true);

            var controller = CreateController(session);
            var result = await controller.ResetPassword(new ForgotPasswordViewModel
            {
                Email = "tampered@school.com",
                NewPassword = "StudentNew123",
                ConfirmPassword = "StudentNew123"
            });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(LoginController.Index), redirect.ActionName);
            Assert.Equal("Password changed successfully. Please login with your new password.", controller.TempData["Messages"]);
            _mockLoginRepo.Verify(r => r.UpdateStudentPasswordAsync(12, "$2a$11$studenthash"), Times.Once);
            Assert.False(session.TryGetValue("ForgotPassword_OtpVerified", out _));
        }

        [Fact]
        public void ForgotPasswordViewModel_ValidatesPerStepWithoutRoleDropdown()
        {
            var step1Model = new ForgotPasswordViewModel
            {
                Step = ForgotPasswordStep.VerifyEmail,
                Email = "user@school.com"
            };
            var step1Results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            Assert.True(System.ComponentModel.DataAnnotations.Validator.TryValidateObject(
                step1Model,
                new System.ComponentModel.DataAnnotations.ValidationContext(step1Model),
                step1Results,
                validateAllProperties: true));

            var step3Model = new ForgotPasswordViewModel
            {
                Step = ForgotPasswordStep.ResetPassword,
                Email = "user@school.com",
                NewPassword = "123",
                ConfirmPassword = "456"
            };
            var step3Results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            Assert.False(System.ComponentModel.DataAnnotations.Validator.TryValidateObject(
                step3Model,
                new System.ComponentModel.DataAnnotations.ValidationContext(step3Model),
                step3Results,
                validateAllProperties: true));
            Assert.Contains(step3Results, r => r.MemberNames.Contains(nameof(ForgotPasswordViewModel.NewPassword)));
            Assert.Contains(step3Results, r => r.MemberNames.Contains(nameof(ForgotPasswordViewModel.ConfirmPassword)));
        }

        private sealed class TestSessionFeature : ISessionFeature
        {
            public TestSessionFeature(ISession session) => Session = session;
            public ISession Session { get; set; }
        }

        private sealed class InMemorySession : ISession
        {
            private readonly Dictionary<string, byte[]> _store = new();
            public string Id { get; } = Guid.NewGuid().ToString("N");
            public bool IsAvailable => true;
            public IEnumerable<string> Keys => _store.Keys;
            public void Clear() => _store.Clear();
            public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
            public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
            public void Remove(string key) => _store.Remove(key);
            public void Set(string key, byte[] value) => _store[key] = value;
            public bool TryGetValue(string key, [NotNullWhen(true)] out byte[]? value) => _store.TryGetValue(key, out value);
        }
    }
}
