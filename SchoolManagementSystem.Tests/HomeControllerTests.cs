using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using SchoolManagementSystem2.Controllers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using Xunit;

namespace SchoolManagementSystem.Tests
{
    public class HomeControllerTests
    {
        private readonly Mock<ILogger<HomeController>> _mockLogger = new();
        private readonly Mock<IResultRepository> _mockResultRepo = new();
        private readonly Mock<IAverageResultRepository> _mockAvgRepo = new();
        private readonly Mock<ITeacherRepository> _mockTeacherRepo = new();
        private readonly Mock<IDirectChatRepository> _mockChatRepo = new();

        private HomeController CreateController()
        {
            var controller = new HomeController(
                _mockLogger.Object,
                _mockResultRepo.Object,
                _mockAvgRepo.Object,
                _mockTeacherRepo.Object,
                _mockChatRepo.Object);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            return controller;
        }

        [Fact]
        public async Task Index_DefaultExamType_LoadsAllStudentsQuarterlyResults()
        {
            // Arrange
            var quarterlyResults = new List<Result>
            {
                new() { StudentId = 1, StudentName = "Alice", Section = "Tenth", Grade = "A", Type = (int)ExamTypeEnum.Quarterly, TotalMarks = 270, Percentage = 90.0, Position = 1, Year = 2026 },
                new() { StudentId = 2, StudentName = "Bob", Section = "Tenth", Grade = "A", Type = (int)ExamTypeEnum.Quarterly, TotalMarks = 240, Percentage = 80.0, Position = 2, Year = 2026 },
                new() { StudentId = 3, StudentName = "Charlie", Section = "Nineth", Grade = "B", Type = (int)ExamTypeEnum.Quarterly, TotalMarks = 210, Percentage = 70.0, Position = 3, Year = 2026 },
                new() { StudentId = 4, StudentName = "Diana", Section = "Eighth", Grade = "C", Type = (int)ExamTypeEnum.Quarterly, TotalMarks = 180, Percentage = 60.0, Position = 4, Year = 2026 }
            };

            _mockResultRepo
                .Setup(r => r.GetOverallResultsByExamTypeAsync((int)ExamTypeEnum.Quarterly))
                .ReturnsAsync(quarterlyResults);
            _mockTeacherRepo
                .Setup(r => r.GetTeachersAsync())
                .ReturnsAsync(new List<Teacher>());

            var controller = CreateController();

            // Act
            var actionResult = await controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(actionResult);
            var model = Assert.IsType<ResultDetails>(viewResult.Model);
            Assert.Equal((int)ExamTypeEnum.Quarterly, model.SelectedExamType);
            Assert.Equal(4, model.Result.Count);
            Assert.All(model.Result, r => Assert.Equal((int)ExamTypeEnum.Quarterly, r.Type));
            _mockResultRepo.Verify(r => r.GetOverallResultsByExamTypeAsync((int)ExamTypeEnum.Quarterly), Times.Once);
        }

        [Fact]
        public async Task Index_WithExplicitExamType_PassesRequestedExamType()
        {
            // Arrange
            _mockResultRepo
                .Setup(r => r.GetOverallResultsByExamTypeAsync((int)ExamTypeEnum.Final))
                .ReturnsAsync(new List<Result>());
            _mockTeacherRepo
                .Setup(r => r.GetTeachersAsync())
                .ReturnsAsync(new List<Teacher>());

            var controller = CreateController();

            // Act
            var actionResult = await controller.Index((int)ExamTypeEnum.Final);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(actionResult);
            var model = Assert.IsType<ResultDetails>(viewResult.Model);
            Assert.Equal((int)ExamTypeEnum.Final, model.SelectedExamType);
            _mockResultRepo.Verify(r => r.GetOverallResultsByExamTypeAsync((int)ExamTypeEnum.Final), Times.Once);
        }

        [Fact]
        public async Task GetTopperResult_WithStudentAndQuarterlyExamType_ReturnsFilteredMarksheet()
        {
            // Arrange
            var details = new List<Result>
            {
                new() { StudentId = 5, StudentName = "Eva", SubjectName = "Maths", Marks = 88, Type = (int)ExamTypeEnum.Quarterly }
            };

            _mockResultRepo
                .Setup(r => r.GetStudentResultDetailByExamTypeAsync(5, (int)ExamTypeEnum.Quarterly))
                .ReturnsAsync(details);

            var controller = CreateController();

            // Act
            var partialResult = await controller.GetTopperResult(5, (int)ExamTypeEnum.Quarterly);

            // Assert
            Assert.Equal("~/Views/Shared/_TopperMarksheet.cshtml", partialResult.ViewName);
            var model = Assert.IsAssignableFrom<List<Result>>(partialResult.Model);
            Assert.Single(model);
            Assert.Equal("Maths", model[0].SubjectName);
        }

        [Theory]
        [InlineData(1, "1st")]
        [InlineData(2, "2nd")]
        [InlineData(3, "3rd")]
        [InlineData(4, "4th")]
        [InlineData(11, "11th")]
        [InlineData(12, "12th")]
        [InlineData(13, "13th")]
        [InlineData(21, "21st")]
        [InlineData(0, "-")]
        public void Result_PositionLabel_FormatsOrdinalsCorrectly(int position, string expected)
        {
            var result = new Result { Position = position };
            Assert.Equal(expected, result.PositionLabel);
        }

        [Fact]
        public async Task Index_PopulatesDashboardSummaryAttendanceClassResultsAndFeeds()
        {
            var mockStudentRepo = new Mock<IStudentRepository>();
            var mockTeacherAttendenceRepo = new Mock<ITeacherAttendenceRepository>();
            var mockDashboardRepo = new Mock<IDashboardRepository>();

            mockStudentRepo.Setup(r => r.GetStudentNameAsync())
                .ReturnsAsync(new List<Student> { new(), new(), new() });
            mockStudentRepo.Setup(r => r.GetTotalNewStudentAsync())
                .ReturnsAsync(new List<Student> { new() });
            mockTeacherAttendenceRepo.Setup(r => r.GetPresentTeachersAsync())
                .ReturnsAsync(new List<TeacherAttendence> { new(), new() });
            mockTeacherAttendenceRepo.Setup(r => r.GetAbsentTeachersAsync())
                .ReturnsAsync(new List<TeacherAttendence> { new() });

            mockDashboardRepo.Setup(r => r.GetTodayStudentAttendanceAsync())
                .ReturnsAsync(new AttendanceOverview { PresentCount = 92, AbsentCount = 8, OnLeaveCount = 0 });
            mockDashboardRepo.Setup(r => r.GetRecentActivitiesAsync(4))
                .ReturnsAsync(new List<DashboardActivityItem>
                {
                    new() { Title = "New admission", Subtitle = "Student registered" }
                });
            mockDashboardRepo.Setup(r => r.GetUpcomingEventsAsync(4))
                .ReturnsAsync(new List<DashboardEventItem>
                {
                    new() { Title = "Unit Test", DateLabel = "10 December" }
                });

            var results = new List<Result>
            {
                new() { StudentId = 1, StudentName = "A", Section = "Class 10", Grade = "A", Type = (int)ExamTypeEnum.Quarterly, Percentage = 90, Year = 2026 },
                new() { StudentId = 2, StudentName = "B", Section = "Class 7", Grade = "A", Type = (int)ExamTypeEnum.Quarterly, Percentage = 80, Year = 2026 },
                new() { StudentId = 3, StudentName = "C", Section = "Class 7", Grade = "B", Type = (int)ExamTypeEnum.Quarterly, Percentage = 76, Year = 2026 }
            };

            _mockResultRepo
                .Setup(r => r.GetOverallResultsByExamTypeAsync((int)ExamTypeEnum.Quarterly))
                .ReturnsAsync(results);
            _mockTeacherRepo
                .Setup(r => r.GetTeachersAsync())
                .ReturnsAsync(new List<Teacher>());

            var controller = new HomeController(
                _mockLogger.Object,
                _mockResultRepo.Object,
                _mockAvgRepo.Object,
                _mockTeacherRepo.Object,
                _mockChatRepo.Object,
                mockStudentRepo.Object,
                mockTeacherAttendenceRepo.Object,
                mockDashboardRepo.Object)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext()
                }
            };

            var actionResult = await controller.Index();

            var viewResult = Assert.IsType<ViewResult>(actionResult);
            var model = Assert.IsType<ResultDetails>(viewResult.Model);
            Assert.Equal(3, model.Dashboard.Summary.TotalStudents);
            Assert.Equal(1, model.Dashboard.Summary.NewAdmissions);
            Assert.Equal(2, model.Dashboard.Summary.PresentTeachers);
            Assert.Equal(1, model.Dashboard.Summary.AbsentTeachers);
            Assert.Equal(92, model.Dashboard.Attendance.AttendancePercentage);
            Assert.Equal("2026-27", model.Dashboard.AcademicYearLabel);
            Assert.Equal(2, model.Dashboard.ClassResults.Count);
            Assert.Equal("Class 7", model.Dashboard.ClassResults[0].ClassName);
            Assert.Equal(78.0, model.Dashboard.ClassResults[0].AveragePercentage);
            Assert.Equal("Class 10", model.Dashboard.ClassResults[1].ClassName);
            Assert.Single(model.Dashboard.RecentActivities);
            Assert.Single(model.Dashboard.UpcomingEvents);
        }
    }
}
