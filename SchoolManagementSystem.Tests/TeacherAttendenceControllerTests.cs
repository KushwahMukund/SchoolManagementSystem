using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using SchoolManagementSystem2.Controllers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using Xunit;

namespace SchoolManagementSystem.Tests
{
    public class TeacherAttendenceControllerTests
    {
        private readonly Mock<ITeacherAttendenceRepository> _mockAttendanceRepo = new();
        private readonly Mock<ITeacherRepository> _mockTeacherRepo = new();

        private TeacherAttendenceController CreateController()
        {
            var controller = new TeacherAttendenceController(_mockAttendanceRepo.Object, _mockTeacherRepo.Object);
            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
            return controller;
        }

        [Fact]
        public async Task Insert_WithValidTeachersJson_SavesAllRecordsAndSetsSuccessMessage()
        {
            _mockAttendanceRepo
                .Setup(r => r.InsertUpdateTeacherAttendenceAsync(It.IsAny<TeacherAttendence>()))
                .ReturnsAsync(1);

            var controller = CreateController();
            var payload = "[{\"TeacherId\":10,\"Status\":true},{\"TeacherId\":11,\"Status\":false}]";

            var result = await controller.Insert(payload);

            var partial = Assert.IsType<PartialViewResult>(result);
            Assert.Equal("~/Views/Shared/_MessagePartial.cshtml", partial.ViewName);
            Assert.Equal(MessageCodeEnum.Success.GetHashCode(), controller.TempData["MessageCode"]);
            Assert.Equal("Attendance saved successfully.", controller.TempData["Messages"]);
            _mockAttendanceRepo.Verify(
                r => r.InsertUpdateTeacherAttendenceAsync(It.Is<TeacherAttendence>(a => a.TeacherId == 10 && a.Status)),
                Times.Once);
            _mockAttendanceRepo.Verify(
                r => r.InsertUpdateTeacherAttendenceAsync(It.Is<TeacherAttendence>(a => a.TeacherId == 11 && !a.Status)),
                Times.Once);
        }

        [Fact]
        public async Task Insert_WithEmptyPayload_SetsWarningAndDoesNotSave()
        {
            var controller = CreateController();

            var result = await controller.Insert(string.Empty);

            Assert.IsType<PartialViewResult>(result);
            Assert.Equal(MessageCodeEnum.Warning.GetHashCode(), controller.TempData["MessageCode"]);
            _mockAttendanceRepo.Verify(
                r => r.InsertUpdateTeacherAttendenceAsync(It.IsAny<TeacherAttendence>()),
                Times.Never);
        }

        [Fact]
        public async Task Insert_WhenRepositoryThrows_SetsErrorMessage()
        {
            _mockAttendanceRepo
                .Setup(r => r.InsertUpdateTeacherAttendenceAsync(It.IsAny<TeacherAttendence>()))
                .ThrowsAsync(new InvalidOperationException("DB error"));

            var controller = CreateController();
            var payload = "[{\"TeacherId\":10,\"Status\":true}]";

            var result = await controller.Insert(payload);

            Assert.IsType<PartialViewResult>(result);
            Assert.Equal(MessageCodeEnum.Error.GetHashCode(), controller.TempData["MessageCode"]);
            Assert.Equal("Failed to save teacher attendance. Please try again.", controller.TempData["Messages"]);
        }
    }
}
