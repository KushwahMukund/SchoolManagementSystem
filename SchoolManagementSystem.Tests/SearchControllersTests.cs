using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using SchoolManagementSystem2.Controllers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Export;
using Xunit;

namespace SchoolManagementSystem.Tests
{
    public class SearchControllersTests
    {
        private static void AttachHttpContext(Controller controller)
        {
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
        }

        [Fact]
        public async Task TeacherController_Search_ReturnsFilteredPartialView()
        {
            var repo = new Mock<ITeacherRepository>();
            var export = new Mock<IExcelExportService>();
            var logger = new Mock<ILogger<TeacherController>>();
            var expected = new PagedResult<Teacher> { Results = new List<Teacher> { new() { TeacherId = 1, Name = "John" } } };
            repo.Setup(r => r.GetTeacherListAsync(1, 10, "John")).ReturnsAsync(expected);

            var controller = new TeacherController(repo.Object, export.Object, logger.Object);
            AttachHttpContext(controller);

            var result = await controller.Search("  John  ", 1);

            Assert.Equal("~/Views/Teacher/_TeacherTable.cshtml", result.ViewName);
            var model = Assert.IsAssignableFrom<PagedResult<Teacher>>(result.Model);
            Assert.Single(model.Results);
            repo.Verify(r => r.GetTeacherListAsync(1, 10, "John"), Times.Once);
        }

        [Fact]
        public async Task StudentController_Search_ReturnsFilteredPartialView()
        {
            var repo = new Mock<IStudentRepository>();
            var export = new Mock<IExcelExportService>();
            var logger = new Mock<ILogger<StudentController>>();
            var expected = new PagedResult<Student> { Results = new List<Student> { new() { StudentId = 1, Name = "Bella" } } };
            repo.Setup(r => r.GetStudentListAsync(1, 10, 0, "Bella")).ReturnsAsync(expected);

            var controller = new StudentController(repo.Object, export.Object, logger.Object);
            AttachHttpContext(controller);

            var result = await controller.Search("Bella", 1);

            Assert.Equal("~/Views/Student/_StudentTable.cshtml", result.ViewName);
            var model = Assert.IsAssignableFrom<PagedResult<Student>>(result.Model);
            Assert.Single(model.Results);
            repo.Verify(r => r.GetStudentListAsync(1, 10, 0, "Bella"), Times.Once);
        }

        [Fact]
        public async Task BroadCastController_Search_ReturnsFilteredPartialView()
        {
            var repo = new Mock<IBroadCastRepository>();
            var expected = new PagedResult<BroadCast> { Results = new List<BroadCast> { new() { BroadCastId = 1, Message = "Holiday" } } };
            repo.Setup(r => r.GetBroadCastListAsync(1, 10, "Holiday")).ReturnsAsync(expected);

            var controller = new BroadCastController(repo.Object);
            AttachHttpContext(controller);

            var result = await controller.Search("Holiday", 1);

            Assert.Equal("~/Views/BroadCast/_BroadCastTable.cshtml", result.ViewName);
            var model = Assert.IsAssignableFrom<PagedResult<BroadCast>>(result.Model);
            Assert.Single(model.Results);
            repo.Verify(r => r.GetBroadCastListAsync(1, 10, "Holiday"), Times.Once);
        }

        [Fact]
        public async Task TimeTableController_Search_ReturnsFilteredPartialView()
        {
            var ttRepo = new Mock<ITimeTableRepository>();
            var subRepo = new Mock<ISubjectRepository>();
            var teacherRepo = new Mock<ITeacherRepository>();
            var export = new Mock<IExcelExportService>();
            var expected = new PagedResult<TimeTable> { Results = new List<TimeTable> { new() { TimeTableId = 1, Day = "Monday" } } };
            ttRepo.Setup(r => r.GetTimeTableListAsync(1, 10, "Monday")).ReturnsAsync(expected);

            var controller = new TimeTableController(ttRepo.Object, subRepo.Object, teacherRepo.Object, export.Object);
            AttachHttpContext(controller);

            var result = await controller.Search("Monday", 1);

            Assert.Equal("~/Views/TimeTable/_TimeTableTable.cshtml", result.ViewName);
            var model = Assert.IsAssignableFrom<PagedResult<TimeTable>>(result.Model);
            Assert.Single(model.Results);
            ttRepo.Verify(r => r.GetTimeTableListAsync(1, 10, "Monday"), Times.Once);
        }

        [Fact]
        public async Task IssueController_Search_ReturnsFilteredPartialView()
        {
            var issueRepo = new Mock<IIssueRepository>();
            var studentRepo = new Mock<IStudentRepository>();
            var export = new Mock<IExcelExportService>();
            var expected = new PagedResult<Issue> { Results = new List<Issue> { new() { IssueId = 1, Type = "Library" } } };
            issueRepo.Setup(r => r.GetIssueListAsync(1, 10, "Library")).ReturnsAsync(expected);

            var controller = new IssueController(issueRepo.Object, studentRepo.Object, export.Object);
            AttachHttpContext(controller);

            var result = await controller.Search("Library", 1);

            Assert.Equal("~/Views/Issue/_IssueTable.cshtml", result.ViewName);
            var model = Assert.IsAssignableFrom<PagedResult<Issue>>(result.Model);
            Assert.Single(model.Results);
            issueRepo.Verify(r => r.GetIssueListAsync(1, 10, "Library"), Times.Once);
        }

        [Fact]
        public async Task ResultController_Search_ReturnsFilteredPartialView()
        {
            var resultRepo = new Mock<IResultRepository>();
            var subRepo = new Mock<ISubjectRepository>();
            var studentRepo = new Mock<IStudentRepository>();
            var examRepo = new Mock<IExamRepository>();
            var crRepo = new Mock<IClassRoomRepository>();
            var crsRepo = new Mock<IClassRoomStudentRepository>();
            var export = new Mock<IExcelExportService>();
            var logger = new Mock<ILogger<ResultController>>();
            var expected = new PagedResult<Result> { Results = new List<Result> { new() { ResultId = 1, StudentName = "Caroline" } } };
            resultRepo.Setup(r => r.GetResultListAsync(1, 10, "Caroline")).ReturnsAsync(expected);

            var controller = new ResultController(resultRepo.Object, subRepo.Object, studentRepo.Object, examRepo.Object, crRepo.Object, crsRepo.Object, export.Object, logger.Object);
            AttachHttpContext(controller);

            var result = await controller.Search("Caroline", 1);

            Assert.Equal("~/Views/Result/_ResultTable.cshtml", result.ViewName);
            var model = Assert.IsAssignableFrom<PagedResult<Result>>(result.Model);
            Assert.Single(model.Results);
            resultRepo.Verify(r => r.GetResultListAsync(1, 10, "Caroline"), Times.Once);
        }

        [Fact]
        public async Task ExamController_Search_ReturnsFilteredPartialView()
        {
            var examRepo = new Mock<IExamRepository>();
            var export = new Mock<IExcelExportService>();
            var expected = new PagedResult<Exam> { Results = new List<Exam> { new() { ExamId = 1022, Name = "Science", Type = (int)ExamTypeEnum.Quarterly } } };
            examRepo.Setup(r => r.GetExamDetailAsync(1, 10, "Quarterly")).ReturnsAsync(expected);

            var controller = new ExamController(examRepo.Object, export.Object);
            AttachHttpContext(controller);

            var result = await controller.Search("Quarterly", 1);

            Assert.Equal("~/Views/Exam/_ExamTable.cshtml", result.ViewName);
            var model = Assert.IsAssignableFrom<PagedResult<Exam>>(result.Model);
            Assert.Single(model.Results);
            examRepo.Verify(r => r.GetExamDetailAsync(1, 10, "Quarterly"), Times.Once);
        }

        [Fact]
        public async Task ClassRoomController_Search_ReturnsFilteredPartialView()
        {
            var crRepo = new Mock<IClassRoomRepository>();
            var teacherRepo = new Mock<ITeacherRepository>();
            var export = new Mock<IExcelExportService>();
            var expected = new PagedResult<ClassRoom> { Results = new List<ClassRoom> { new() { ClassRoomId = 19, Section = "Tenth", Grade = "A" } } };
            crRepo.Setup(r => r.GetClassroomListAsync(1, 10, "Tenth")).ReturnsAsync(expected);

            var controller = new ClassRoomController(crRepo.Object, teacherRepo.Object, export.Object);
            AttachHttpContext(controller);

            var result = await controller.Search("Tenth", 1);

            Assert.Equal("~/Views/ClassRoom/_ClassRoomTable.cshtml", result.ViewName);
            var model = Assert.IsAssignableFrom<PagedResult<ClassRoom>>(result.Model);
            Assert.Single(model.Results);
            crRepo.Verify(r => r.GetClassroomListAsync(1, 10, "Tenth"), Times.Once);
        }

        [Fact]
        public async Task ClassRoomStudentController_Search_ReturnsFilteredPartialView()
        {
            var crsRepo = new Mock<IClassRoomStudentRepository>();
            var crRepo = new Mock<IClassRoomRepository>();
            var studentRepo = new Mock<IStudentRepository>();
            var export = new Mock<IExcelExportService>();
            var expected = new PagedResult<ClassRoomStudent> { Results = new List<ClassRoomStudent> { new() { ClassRoomStudentId = 29, Name = "Caroline", Section = "Tenth" } } };
            crsRepo.Setup(r => r.GetClassRoomStudentListAsync(1, 10, "Caroline")).ReturnsAsync(expected);

            var controller = new ClassRoomStudentController(crsRepo.Object, crRepo.Object, studentRepo.Object, export.Object);
            AttachHttpContext(controller);

            var result = await controller.Search("Caroline", 1);

            Assert.Equal("~/Views/ClassRoomStudent/_ClassRoomStudentTable.cshtml", result.ViewName);
            var model = Assert.IsAssignableFrom<PagedResult<ClassRoomStudent>>(result.Model);
            Assert.Single(model.Results);
            crsRepo.Verify(r => r.GetClassRoomStudentListAsync(1, 10, "Caroline"), Times.Once);
        }
    }
}
