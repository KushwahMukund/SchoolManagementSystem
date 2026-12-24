using Microsoft.AspNetCore.Authorization;
using Moq;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Import;
using System.Reflection;
using System.Text;
using Xunit;

namespace SchoolManagementSystem.Tests
{
    public class BulkImportTests
    {
        private readonly Mock<ITeacherRepository> _teacherRepo = new();
        private readonly Mock<IStudentRepository> _studentRepo = new();
        private readonly Mock<ISubjectRepository> _subjectRepo = new();
        private readonly Mock<IClassRoomRepository> _classRoomRepo = new();
        private readonly Mock<IClassRoomStudentRepository> _classRoomStudentRepo = new();
        private readonly Mock<ITimeTableRepository> _timeTableRepo = new();

        private BulkImportService CreateService()
            => new(
                _teacherRepo.Object,
                _studentRepo.Object,
                _subjectRepo.Object,
                _classRoomRepo.Object,
                _classRoomStudentRepo.Object,
                _timeTableRepo.Object);

        [Fact]
        public void MvcBulkImportController_RequiresAdminOnlyPolicy()
        {
            var attr = typeof(SchoolManagementSystem2.Controllers.BulkImportController)
                .GetCustomAttribute<AuthorizeAttribute>();
            Assert.NotNull(attr);
            Assert.Equal("AdminOnly", attr.Policy);
        }

        [Fact]
        public void ApiBulkImportController_RequiresAdminOnlyPolicy()
        {
            var attr = typeof(SchoolManagementSystem2.API.Controllers.BulkImportController)
                .GetCustomAttribute<AuthorizeAttribute>();
            Assert.NotNull(attr);
            Assert.Equal("AdminOnly", attr.Policy);
        }

        [Theory]
        [InlineData("Teacher", BulkImportEntity.Teacher)]
        [InlineData("teachers", BulkImportEntity.Teacher)]
        [InlineData("student", BulkImportEntity.Student)]
        [InlineData("Class", BulkImportEntity.ClassRoom)]
        [InlineData("student-class", BulkImportEntity.ClassRoomStudent)]
        [InlineData("timetable", BulkImportEntity.TimeTable)]
        [InlineData("subject", BulkImportEntity.Subject)]
        public void TryParseEntity_SupportsAliases(string raw, BulkImportEntity expected)
        {
            var service = CreateService();
            Assert.True(service.TryParseEntity(raw, out var parsed));
            Assert.Equal(expected, parsed);
        }

        [Fact]
        public async Task ImportTeachers_FromExcelTemplate_InsertsValidRow()
        {
            _teacherRepo.Setup(r => r.InsertUpdateTeacherAsync(It.IsAny<Teacher>())).ReturnsAsync(0);
            var service = CreateService();

            var templateBytes = service.GenerateTemplateExcel(BulkImportEntity.Teacher);
            using var stream = new MemoryStream(templateBytes);

            var result = await service.ImportAsync(BulkImportEntity.Teacher, stream, "Teacher_Template.xlsx", 1);

            Assert.Equal(1, result.TotalRows);
            Assert.Equal(1, result.InsertedCount);
            Assert.Equal(0, result.SkippedCount);
            Assert.Equal(0, result.FailedCount);
            _teacherRepo.Verify(r => r.InsertUpdateTeacherAsync(It.Is<Teacher>(t =>
                t.Email == "riya.kapoor@vidhyalayam.edu.in" &&
                t.EmployeeId == "EMP101" &&
                t.CreatedBy == 1)), Times.Once);
        }

        [Fact]
        public async Task ImportTeachers_FromCsv_HandlesQuotedCommasDuplicatesAndValidationErrors()
        {
            _teacherRepo
                .Setup(r => r.InsertUpdateTeacherAsync(It.Is<Teacher>(t => t.Email == "new@vidhyalayam.edu.in")))
                .ReturnsAsync(0);
            _teacherRepo
                .Setup(r => r.InsertUpdateTeacherAsync(It.Is<Teacher>(t => t.Email == "dup@vidhyalayam.edu.in")))
                .ReturnsAsync(1);

            var csv = string.Join("\r\n", new[]
            {
                "EmployeeId,Name,Email,Gender,DateOfBirth,Phone,Address,EmploymentType",
                "EMP201,New Teacher,new@vidhyalayam.edu.in,Female,1990-01-15,9800000001,\"10, Main Road, Pune\",Full-Time",
                "EMP202,Dup Teacher,dup@vidhyalayam.edu.in,Male,1988-03-20,9800000002,\"20, Park Street, Delhi\",Full-Time",
                "EMP203,Bad Email,not-an-email,Male,1988-03-20,9800000003,Some Address,Full-Time"
            });

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));
            var service = CreateService();

            var result = await service.ImportAsync(BulkImportEntity.Teacher, stream, "teachers.csv", 1);

            Assert.Equal(3, result.TotalRows);
            Assert.Equal(1, result.InsertedCount);
            Assert.Equal(1, result.SkippedCount);
            Assert.Equal(1, result.FailedCount);
        }

        [Fact]
        public async Task ImportStudents_FromCsvTemplate_InsertsValidRow()
        {
            _studentRepo.Setup(r => r.InsertUpdateStudentAsync(It.IsAny<Student>())).ReturnsAsync(0);
            var service = CreateService();

            var csvBytes = service.GenerateTemplateCsv(BulkImportEntity.Student);
            using var stream = new MemoryStream(csvBytes);

            var result = await service.ImportAsync(BulkImportEntity.Student, stream, "Student_Template.csv", 1);

            Assert.Equal(1, result.TotalRows);
            Assert.Equal(1, result.InsertedCount);
            Assert.Equal(0, result.FailedCount);
            _studentRepo.Verify(r => r.InsertUpdateStudentAsync(It.Is<Student>(s =>
                s.AdmissionNumber == "ADM-2026-201" &&
                s.Class == "Class 5" &&
                s.Section == "A")), Times.Once);
        }

        [Fact]
        public async Task Import_RejectsUnsupportedExtension()
        {
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes("hello"));
            var service = CreateService();

            var result = await service.ImportAsync(BulkImportEntity.Teacher, stream, "teachers.txt", 1);

            Assert.Equal(0, result.InsertedCount);
            Assert.Equal(1, result.FailedCount);
            Assert.Contains(".xlsx", result.Errors[0].Message);
        }

        [Fact]
        public async Task ImportSubjects_FromExcelTemplate_InsertsAndSkipsDuplicates()
        {
            _subjectRepo.Setup(r => r.InsertUpdateSubjectAsync(It.Is<Subject>(s => s.SubjectCode == "SUB-101"))).ReturnsAsync(50);
            var service = CreateService();

            var bytes = service.GenerateTemplateExcel(BulkImportEntity.Subject);
            using var stream = new MemoryStream(bytes);

            var result = await service.ImportAsync(BulkImportEntity.Subject, stream, "Subject_Template.xlsx", 1);

            Assert.Equal(1, result.InsertedCount);
            Assert.Equal(0, result.FailedCount);

            _subjectRepo.Setup(r => r.InsertUpdateSubjectAsync(It.Is<Subject>(s => s.SubjectCode == "SUB-101"))).ReturnsAsync(-2);
            using var dupStream = new MemoryStream(bytes);
            var dupResult = await service.ImportAsync(BulkImportEntity.Subject, dupStream, "Subject_Template.xlsx", 1);
            Assert.Equal(0, dupResult.InsertedCount);
            Assert.Equal(1, dupResult.SkippedCount);
        }

        [Fact]
        public async Task ImportClassRooms_ResolvesTeacherByEmployeeIdAndSkipsExisting()
        {
            _teacherRepo.Setup(r => r.GetTeachersAsync()).ReturnsAsync(new List<Teacher>
            {
                new() { TeacherId = 1009, EmployeeId = "EMP007", Email = "aarav@vidhyalayam.edu.in", Name = "Aarav" }
            });
            _classRoomRepo.Setup(r => r.GetClassRoomNameAsync()).ReturnsAsync(new List<ClassRoom>
            {
                new() { ClassRoomId = 1024, Section = "First", Grade = "B", TeacherId = 1009 }
            });
            _classRoomRepo.Setup(r => r.InsertUpdateClassRoomAsync(It.IsAny<ClassRoom>())).ReturnsAsync(2000);

            var csv = string.Join("\n", new[]
            {
                "Section,Grade,EmployeeId",
                "Fifth,C,EMP007",
                "First,B,EMP007"
            });

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));
            var service = CreateService();

            var result = await service.ImportAsync(BulkImportEntity.ClassRoom, stream, "classes.csv", 1);

            Assert.Equal(2, result.TotalRows);
            Assert.Equal(1, result.InsertedCount);
            Assert.Equal(1, result.SkippedCount);
            Assert.Equal(0, result.FailedCount);
        }

        [Fact]
        public async Task ImportClassRoomStudents_ResolvesByClassAndAdmissionNumber()
        {
            _classRoomRepo.Setup(r => r.GetClassRoomNameAsync()).ReturnsAsync(new List<ClassRoom>
            {
                new() { ClassRoomId = 1024, Section = "First", Grade = "B" }
            });
            _studentRepo.Setup(r => r.GetStudentNameAsync()).ReturnsAsync(new List<Student>
            {
                new() { StudentId = 1011, AdmissionNumber = "ADM-2026-001", Email = "s1@student.vidhyalayam.edu.in" }
            });
            _classRoomStudentRepo.Setup(r => r.InsertUpdateClassRoomStudentAsync(It.IsAny<ClassRoomStudent>())).ReturnsAsync(1);

            var bytes = CreateService().GenerateTemplateCsv(BulkImportEntity.ClassRoomStudent);
            using var stream = new MemoryStream(bytes);
            var service = CreateService();

            var result = await service.ImportAsync(BulkImportEntity.ClassRoomStudent, stream, "assignments.csv", 1);

            Assert.Equal(1, result.InsertedCount);
            Assert.Equal(0, result.FailedCount);
            _classRoomStudentRepo.Verify(r => r.InsertUpdateClassRoomStudentAsync(It.Is<ClassRoomStudent>(x =>
                x.ClassRoomId == 1024 && x.StudentIds.Contains("1011"))), Times.Once);
        }

        [Fact]
        public async Task ImportTimeTable_ResolvesByEmployeeIdAndSubjectCode()
        {
            _teacherRepo.Setup(r => r.GetTeachersAsync()).ReturnsAsync(new List<Teacher>
            {
                new() { TeacherId = 1009, EmployeeId = "EMP007", Name = "Aarav" }
            });
            _subjectRepo.Setup(r => r.GetSubjectByNameAsync()).ReturnsAsync(new List<Subject>
            {
                new() { SubjectId = 11, SubjectCode = "SUB-011", Name = "English" }
            });
            _timeTableRepo.Setup(r => r.InsertupdateTimeTableAsync(It.IsAny<TimeTable>())).ReturnsAsync(99);

            var bytes = CreateService().GenerateTemplateExcel(BulkImportEntity.TimeTable);
            using var stream = new MemoryStream(bytes);
            var service = CreateService();

            var result = await service.ImportAsync(BulkImportEntity.TimeTable, stream, "timetable.xlsx", 1);

            Assert.Equal(1, result.InsertedCount);
            Assert.Equal(0, result.FailedCount);
            _timeTableRepo.Verify(r => r.InsertupdateTimeTableAsync(It.Is<TimeTable>(t =>
                t.TeacherId == 1009 && t.SubjectId == 11 && t.Day == "Monday" && t.Time == "10:00-11:00")), Times.Once);
        }
    }
}
