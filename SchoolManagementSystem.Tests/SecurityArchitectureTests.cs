using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Controllers;
using System.Reflection;
using Xunit;

namespace SchoolManagementSystem.Tests
{
    public class SecurityArchitectureTests
    {
        [Theory]
        [InlineData(typeof(StudentController))]
        [InlineData(typeof(TeacherController))]
        [InlineData(typeof(ClassRoomController))]
        [InlineData(typeof(ExamController))]
        [InlineData(typeof(TimeTableController))]
        [InlineData(typeof(SubjectController))]
        [InlineData(typeof(IssueController))]
        [InlineData(typeof(BroadCastController))]
        [InlineData(typeof(ResultController))]
        [InlineData(typeof(RoleManagementController))]
        [InlineData(typeof(ChatBotController))]
        [InlineData(typeof(BulkImportController))]
        public void ProtectedControllers_MustHaveAuthorizeAttribute(Type controllerType)
        {
            var authAttribute = controllerType.GetCustomAttribute<AuthorizeAttribute>(inherit: true);
            Assert.NotNull(authAttribute);
        }

        [Fact]
        public void BulkImportControllers_MustRequireAdminOnlyPolicyAndAntiForgery()
        {
            var mvcAttr = typeof(BulkImportController).GetCustomAttribute<AuthorizeAttribute>();
            Assert.NotNull(mvcAttr);
            Assert.Equal("AdminOnly", mvcAttr.Policy);

            var uploadMethod = typeof(BulkImportController).GetMethod(nameof(BulkImportController.Upload));
            Assert.NotNull(uploadMethod);
            Assert.NotNull(uploadMethod!.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());

            var apiAttr = typeof(SchoolManagementSystem2.API.Controllers.BulkImportController).GetCustomAttribute<AuthorizeAttribute>();
            Assert.NotNull(apiAttr);
            Assert.Equal("AdminOnly", apiAttr.Policy);
        }

        [Fact]
        public void RoleManagementController_MustRequireAdminRole()
        {
            var authAttribute = typeof(RoleManagementController).GetCustomAttribute<AuthorizeAttribute>();
            Assert.NotNull(authAttribute);
            Assert.Equal("Admin", authAttribute.Roles);
        }

        [Fact]
        public void LoginController_IndexPost_MustHaveValidateAntiForgeryToken()
        {
            var method = typeof(LoginController).GetMethod(nameof(LoginController.Index), new[] { typeof(SchoolManagementSystem2.Models.Login) });
            Assert.NotNull(method);

            var antiForgery = method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>();
            Assert.NotNull(antiForgery);
        }

        [Fact]
        public void LoginController_LogoutPost_MustHaveValidateAntiForgeryToken()
        {
            var method = typeof(LoginController).GetMethod(nameof(LoginController.Logout));
            Assert.NotNull(method);

            var antiForgery = method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>();
            Assert.NotNull(antiForgery);
        }

        [Fact]
        public void LoginController_ForgotPasswordPostActions_MustHaveValidateAntiForgeryToken()
        {
            var sendOtp = typeof(LoginController).GetMethod(nameof(LoginController.SendOtp), new[] { typeof(SchoolManagementSystem2.Models.ForgotPasswordViewModel) });
            var verifyOtp = typeof(LoginController).GetMethod(nameof(LoginController.VerifyOtp), new[] { typeof(SchoolManagementSystem2.Models.ForgotPasswordViewModel) });
            var resetPassword = typeof(LoginController).GetMethod(nameof(LoginController.ResetPassword), new[] { typeof(SchoolManagementSystem2.Models.ForgotPasswordViewModel) });

            Assert.NotNull(sendOtp);
            Assert.NotNull(verifyOtp);
            Assert.NotNull(resetPassword);

            Assert.NotNull(sendOtp!.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
            Assert.NotNull(verifyOtp!.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
            Assert.NotNull(resetPassword!.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
        }
    }
}
