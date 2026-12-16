using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using Xunit;

namespace SchoolManagementSystem.Tests
{
    public class GenericRepositoryTests
    {
        private static DbContext CreateTestDbContext()
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:SchoolManagementSystem"] = "Server=localhost;Database=SchoolManagementSystem;Integrated Security=true;TrustServerCertificate=True"
                })
                .Build();

            return new DbContext(config);
        }

        private static IMapper CreateMapper()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            return config.CreateMapper();
        }

        [Fact]
        public void Constructor_NullDbContext_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new GenericRepository<Subject>(null!));
        }

        [Theory]
        [InlineData(null)]
        [InlineData(0)]
        [InlineData(-5)]
        public async Task GetByIdAsync_WithInvalidId_ReturnsNullWithoutQuerying(int? id)
        {
            var repo = new GenericRepository<Subject>(CreateTestDbContext(), CreateMapper());
            var result = await repo.GetByIdAsync("GetSubjectById", "@SubjectId", id);
            Assert.Null(result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task DeleteAsync_WithInvalidId_ReturnsZeroWithoutQuerying(int? id)
        {
            var repo = new GenericRepository<Subject>(CreateTestDbContext(), CreateMapper());
            var deleted = await repo.DeleteAsync("DeleteSubject", "@SubjectId", id);
            Assert.Equal(0, deleted);
        }

        [Fact]
        public void OpenGenericRegistration_ResolvesIGenericRepositoryAndAutoMapper()
        {
            var services = new ServiceCollection();
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:SchoolManagementSystem"] = "Server=localhost;Database=SchoolManagementSystem;Integrated Security=true;TrustServerCertificate=True"
                })
                .Build();

            services.AddSingleton<IConfiguration>(config);
            services.AddSingleton<DbContext>();
            services.AddAutoMapper(typeof(MappingProfile).Assembly);
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();

            var subjectRepo = scope.ServiceProvider.GetRequiredService<IGenericRepository<Subject>>();
            var studentRepo = scope.ServiceProvider.GetRequiredService<IGenericRepository<Student>>();
            var mapper = scope.ServiceProvider.GetRequiredService<IMapper>();

            Assert.IsType<GenericRepository<Subject>>(subjectRepo);
            Assert.IsType<GenericRepository<Student>>(studentRepo);
            Assert.NotNull(mapper);
        }

        [Fact]
        public void MappingProfile_MapsAllDbRecordsToDomainModels()
        {
            var mapper = CreateMapper();

            var subject = mapper.Map<Subject>(new SubjectDbRecord { SubjectId = 1, SubjectCode = "SUB1", Name = "Math", SubjectType = null, Status = "" });
            Assert.Equal("Core", subject.SubjectType);
            Assert.Equal("Active", subject.Status);
            Assert.Equal(string.Empty, subject.Description);

            var teacher = mapper.Map<Teacher>(new TeacherDbRecord
            {
                TeacherId = 10,
                EmployeeId = "EMP-010",
                Name = "Jane",
                Sex = "FeMale",
                Designation = "Principal",
                Specialization = "Maths",
                Qualification = "M.Ed",
                EmploymentType = "Full-Time",
                Status = "",
                AttendanceStatus = true,
                EmergencyContact = "9876543210",
                BloodGroup = "A+"
            });
            Assert.Equal("EMP-010", teacher.EmployeeId);
            Assert.Equal("Female", teacher.Sex);
            Assert.Equal("Principal", teacher.Designation);
            Assert.Equal("Maths", teacher.Specialization);
            Assert.Equal("M.Ed", teacher.Qualification);
            Assert.Equal("Full-Time", teacher.EmploymentType);
            Assert.Equal("Active", teacher.Status);
            Assert.True(teacher.AttendanceStatus);
            Assert.Equal("9876543210", teacher.EmergencyContact);
            Assert.Equal("A+", teacher.BloodGroup);

            var student = mapper.Map<Student>(new StudentDbRecord
            {
                StudentId = 20,
                AdmissionNumber = "ADM-020",
                AdmissionDate = new DateTime(2026, 4, 1),
                Class = "Class 10",
                Section = "B",
                RollNumber = "15",
                AcademicYear = "2026-27",
                Name = "Alice",
                FatherPhone = "9000000001",
                MotherPhone = "9000000002",
                GuardianName = "Uncle Sam",
                GuardianRelationship = "Uncle",
                EmergencyContact = "9000000003",
                BloodGroup = "B+",
                PreviousSchool = "ABC Public School",
                StudentStatus = ""
            });
            Assert.Equal("ADM-020", student.AdmissionNumber);
            Assert.Equal(new DateTime(2026, 4, 1), student.AdmissionDate);
            Assert.Equal("Class 10", student.Class);
            Assert.Equal("B", student.Section);
            Assert.Equal("15", student.RollNumber);
            Assert.Equal("2026-27", student.AcademicYear);
            Assert.Equal("9000000001", student.FatherPhone);
            Assert.Equal("9000000002", student.MotherPhone);
            Assert.Equal("Uncle Sam", student.GuardianName);
            Assert.Equal("Uncle", student.GuardianRelationship);
            Assert.Equal("9000000003", student.EmergencyContact);
            Assert.Equal("B+", student.BloodGroup);
            Assert.Equal("ABC Public School", student.PreviousSchool);
            Assert.Equal("Active", student.StudentStatus);

            var issue = mapper.Map<Issue>(new IssueDbRecord { IssueId = 2, IsResolve = true, StudentName = "Alice" });
            Assert.True(issue.IsResolved);
            Assert.Equal("Alice", issue.Name);

            var timetable = mapper.Map<TimeTable>(new TimeTableDbRecord { TimeTableId = 3, Sname = "Science", Tname = "Bob" });
            Assert.Equal("Science", timetable.SubjectName);
            Assert.Equal("Bob", timetable.TeacherName);

            var topper = mapper.Map<Result>(new ResultDbRecord { StudentId = 4, Total = 450, avreg = 90.5 });
            Assert.Equal(450, topper.TotalMarks);
            Assert.Equal(90.5, topper.Percentage);

            var chat = mapper.Map<DirectChat>(new DirectChatDbRecord { Name = "TeacherA", Image = "a.png", Message = "Hi" });
            Assert.Equal("TeacherA", chat.TeacherName);
            Assert.Equal("a.png", chat.TeacherImage);

            var crs = mapper.Map<ClassRoomStudent>(new ClassRoomStudentDbRecord { ClassRoomStudentId = 5, StudentId = 42 });
            Assert.Single(crs.StudentIds);
            Assert.Equal("42", crs.StudentIds[0]);

            var avg = mapper.Map<AverageResult>(new List<AverageResultRowRecord>
            {
                new() { YR = "2025", TENTH = 88.5m, FOURTH = 91.2m }
            });
            Assert.Equal(new[] { "2025" }, avg.Year);
            Assert.Equal(new[] { 88.5m }, avg.AverageTenthPassStudent);
            Assert.Equal(new[] { 91.2m }, avg.AverageTwelvethPassStudent);
        }

        [Theory]
        [InlineData(typeof(SubjectRepository), typeof(IGenericRepository<Subject>))]
        [InlineData(typeof(TeacherRepository), typeof(IGenericRepository<Teacher>))]
        [InlineData(typeof(StudentRepository), typeof(IGenericRepository<Student>))]
        [InlineData(typeof(ExamRepository), typeof(IGenericRepository<Exam>))]
        [InlineData(typeof(BroadCastRepository), typeof(IGenericRepository<BroadCast>))]
        [InlineData(typeof(IssueRepository), typeof(IGenericRepository<Issue>))]
        [InlineData(typeof(ClassRoomRepository), typeof(IGenericRepository<ClassRoom>))]
        [InlineData(typeof(ClassRoomStudentRepository), typeof(IGenericRepository<ClassRoomStudent>))]
        [InlineData(typeof(TimeTableRepository), typeof(IGenericRepository<TimeTable>))]
        [InlineData(typeof(AttendenceRepository), typeof(IGenericRepository<Attendence>))]
        [InlineData(typeof(TeacherAttendanceRepository), typeof(IGenericRepository<TeacherAttendence>))]
        [InlineData(typeof(ResultRepository), typeof(IGenericRepository<Result>))]
        [InlineData(typeof(AverageResultRepository), typeof(IGenericRepository<AverageResult>))]
        [InlineData(typeof(RoleManagementRepository), typeof(IGenericRepository<RoleDetail>))]
        [InlineData(typeof(LoginRepository), typeof(IGenericRepository<Login>))]
        [InlineData(typeof(DirectChatRepository), typeof(IGenericRepository<DirectChat>))]
        [InlineData(typeof(MessageRepository), typeof(IGenericRepository<Message>))]
        public void AllDomainRepositories_ImplementIGenericRepository(Type repoType, Type expectedGenericInterface)
        {
            Assert.True(expectedGenericInterface.IsAssignableFrom(repoType));
        }
    }
}
