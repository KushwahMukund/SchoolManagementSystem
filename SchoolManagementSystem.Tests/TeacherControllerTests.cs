using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Logging;
using Moq;
using SchoolManagementSystem2.Controllers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Export;
using Xunit;

namespace SchoolManagementSystem.Tests
{
    public class TeacherControllerTests
    {
        private readonly Mock<ITeacherRepository> _mockTeacherRepo = new();
        private readonly Mock<ISubjectRepository> _mockSubjectRepo = new();
        private readonly Mock<IExcelExportService> _mockExportService = new();
        private readonly Mock<ILogger<TeacherController>> _mockLogger = new();

        private TeacherController CreateController()
        {
            var controller = new TeacherController(
                _mockTeacherRepo.Object,
                _mockExportService.Object,
                _mockLogger.Object,
                _mockSubjectRepo.Object);

            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };
            controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());

            return controller;
        }

        [Fact]
        public async Task Create_Get_NewTeacher_PopulatesSubjectsAndDefaultStatus()
        {
            var subjects = new List<Subject>
            {
                new() { SubjectId = 1, SubjectCode = "SUB-009", Name = "Hindi" },
                new() { SubjectId = 2, SubjectCode = "SUB-010", Name = "Maths" }
            };
            _mockSubjectRepo.Setup(r => r.GetSubjectByNameAsync()).ReturnsAsync(subjects);

            var controller = CreateController();
            var result = await controller.Create((int?)null);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<Teacher>(viewResult.Model);
            Assert.Equal("Active", model.Status);
            Assert.NotNull(model.Subjects);
            Assert.Equal(2, model.Subjects.Count);
        }

        [Fact]
        public async Task Create_Get_ExistingTeacher_PopulatesSubjects()
        {
            var existing = new Teacher
            {
                TeacherId = 10,
                EmployeeId = "EMP-010",
                Name = "Jane Doe",
                Sex = "Female",
                Designation = "PGT",
                Specialization = "Maths",
                Qualification = "M.Sc, B.Ed",
                EmploymentType = "Full-Time",
                Status = "On Leave",
                EmergencyContact = "9999999999",
                BloodGroup = "O+"
            };
            var subjects = new List<Subject> { new() { SubjectId = 2, Name = "Maths" } };

            _mockTeacherRepo.Setup(r => r.GetTeacherByIdAsync(10)).ReturnsAsync(existing);
            _mockSubjectRepo.Setup(r => r.GetSubjectByNameAsync()).ReturnsAsync(subjects);

            var controller = CreateController();
            var result = await controller.Create(10);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<Teacher>(viewResult.Model);
            Assert.Equal("EMP-010", model.EmployeeId);
            Assert.Equal("On Leave", model.Status);
            Assert.Single(model.Subjects!);
        }

        [Fact]
        public async Task Create_Post_ValidTeacherWithNewFields_SavesAndRedirects()
        {
            var teacher = new Teacher
            {
                EmployeeId = "EMP-101",
                Name = "John Smith",
                Email = "john@school.com",
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                DateOfBirth = new DateTime(1990, 5, 12),
                Sex = "Male",
                Phone = "9876543210",
                Address = "123 School Lane",
                Designation = "TGT",
                Specialization = "Science",
                Qualification = "M.Sc, B.Ed",
                EmploymentType = "Full-Time",
                Status = "Active",
                EmergencyContact = "9123456789",
                BloodGroup = "AB+"
            };
            _mockTeacherRepo.Setup(r => r.InsertUpdateTeacherAsync(teacher)).ReturnsAsync(0);

            var controller = CreateController();
            var result = await controller.Create(teacher);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(TeacherController.Index), redirect.ActionName);
            _mockTeacherRepo.Verify(r => r.InsertUpdateTeacherAsync(teacher), Times.Once);
        }

        [Fact]
        public async Task Create_Post_InvalidDropdownOptions_ReturnsViewWithErrorsAndSubjects()
        {
            _mockSubjectRepo.Setup(r => r.GetSubjectByNameAsync()).ReturnsAsync(new List<Subject>
            {
                new() { SubjectId = 1, Name = "Maths" }
            });

            var teacher = new Teacher
            {
                Name = "John Smith",
                Email = "john@school.com",
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                DateOfBirth = new DateTime(1990, 5, 12),
                Sex = "Other",
                Phone = "9876543210",
                Address = "123 School Lane",
                Designation = "Dean",
                EmploymentType = "Freelance",
                Status = "Suspended",
                BloodGroup = "Z+"
            };

            var controller = CreateController();
            var result = await controller.Create(teacher);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<Teacher>(viewResult.Model);
            Assert.False(controller.ModelState.IsValid);
            Assert.True(controller.ModelState.ContainsKey(nameof(Teacher.Sex)));
            Assert.True(controller.ModelState.ContainsKey(nameof(Teacher.Designation)));
            Assert.True(controller.ModelState.ContainsKey(nameof(Teacher.EmploymentType)));
            Assert.True(controller.ModelState.ContainsKey(nameof(Teacher.Status)));
            Assert.True(controller.ModelState.ContainsKey(nameof(Teacher.BloodGroup)));
            Assert.NotNull(model.Subjects);
            Assert.Single(model.Subjects);
            _mockTeacherRepo.Verify(r => r.InsertUpdateTeacherAsync(It.IsAny<Teacher>()), Times.Never);
        }

        [Fact]
        public void TeacherModel_MissingRequiredEmploymentType_FailsDataAnnotationsValidation()
        {
            var teacher = new Teacher
            {
                Name = "John Smith",
                Email = "john@school.com",
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                DateOfBirth = new DateTime(1990, 5, 12),
                Sex = "Male",
                Address = "123 School Lane",
                Phone = "9876543210",
                Status = "Active",
                EmploymentType = ""
            };

            var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            var isValid = System.ComponentModel.DataAnnotations.Validator.TryValidateObject(
                teacher,
                new System.ComponentModel.DataAnnotations.ValidationContext(teacher),
                results,
                validateAllProperties: true);

            Assert.False(isValid);
            Assert.Contains(results, r => r.MemberNames.Contains(nameof(Teacher.EmploymentType)));
        }

        [Fact]
        public async Task Export_IncludesAllNewTeacherColumns()
        {
            var teachers = new List<Teacher>
            {
                new()
                {
                    TeacherId = 1,
                    EmployeeId = "EMP-001",
                    Name = "John Smith",
                    Email = "john@school.com",
                    Sex = "Male",
                    Phone = "9876543210",
                    Address = "123 Main St",
                    Designation = "PRT",
                    Specialization = "Hindi",
                    Qualification = "B.Ed",
                    EmploymentType = "Full-Time",
                    Status = "Active",
                    EmergencyContact = "9123456789",
                    BloodGroup = "O+"
                }
            };
            IDictionary<string, Func<Teacher, object?>>? capturedColumns = null;
            _mockTeacherRepo.Setup(r => r.GetTeachersAsync()).ReturnsAsync(teachers);
            _mockExportService
                .Setup(s => s.ExportToExcel(teachers, "Teacher", It.IsAny<IDictionary<string, Func<Teacher, object?>>>()))
                .Callback<IEnumerable<Teacher>, string, IDictionary<string, Func<Teacher, object?>>>((_, _, cols) => capturedColumns = cols)
                .Returns(new byte[] { 1, 2, 3 });

            var controller = CreateController();
            var result = await controller.Export();

            Assert.IsType<FileContentResult>(result);
            Assert.NotNull(capturedColumns);
            Assert.True(capturedColumns!.ContainsKey("Employee ID"));
            Assert.True(capturedColumns.ContainsKey("Gender"));
            Assert.True(capturedColumns.ContainsKey("Designation"));
            Assert.True(capturedColumns.ContainsKey("Specialization"));
            Assert.True(capturedColumns.ContainsKey("Qualification"));
            Assert.True(capturedColumns.ContainsKey("Employment Type"));
            Assert.True(capturedColumns.ContainsKey("Status"));
            Assert.True(capturedColumns.ContainsKey("Emergency Contact"));
            Assert.True(capturedColumns.ContainsKey("Blood Group"));
        }

        [Fact]
        public async Task Create_Post_DuplicateEmployeeId_ReturnsViewWithEmployeeIdError()
        {
            _mockSubjectRepo.Setup(r => r.GetSubjectByNameAsync()).ReturnsAsync(new List<Subject>());
            var teacher = new Teacher
            {
                TeacherId = 0,
                EmployeeId = "EMP-001",
                Name = "Jane Doe",
                Email = "jane@school.com",
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                DateOfBirth = new DateTime(1992, 4, 10),
                Sex = "Female",
                Address = "456 School Rd",
                Phone = "9876543210",
                EmploymentType = "Full-Time",
                Status = "Active"
            };
            _mockTeacherRepo.Setup(r => r.InsertUpdateTeacherAsync(teacher)).ReturnsAsync(2);

            var controller = CreateController();
            var result = await controller.Create(teacher);

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.False(controller.ModelState.IsValid);
            Assert.True(controller.ModelState.ContainsKey(nameof(Teacher.EmployeeId)));
            Assert.Equal("Employee ID already exists.", controller.TempData["Messages"]);
        }

        [Fact]
        public void TeacherModel_EditWithoutPassword_PassesValidation()
        {
            var teacher = new Teacher
            {
                TeacherId = 5,
                EmployeeId = "EMP-005",
                Name = "Jane Doe",
                Email = "jane@school.com",
                Password = null,
                ConfirmPassword = null,
                DateOfBirth = new DateTime(1992, 4, 10),
                Sex = "Female",
                Address = "456 School Rd",
                Phone = "9876543210",
                EmploymentType = "Part-Time",
                Status = "Active"
            };

            var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            var isValid = System.ComponentModel.DataAnnotations.Validator.TryValidateObject(
                teacher,
                new System.ComponentModel.DataAnnotations.ValidationContext(teacher),
                results,
                validateAllProperties: true);

            Assert.True(isValid);
            Assert.Empty(results);
        }

        [Fact]
        public void TeacherModel_CreateWithoutPassword_FailsValidation()
        {
            var teacher = new Teacher
            {
                TeacherId = 0,
                Name = "Jane Doe",
                Email = "jane@school.com",
                Password = "",
                ConfirmPassword = "",
                DateOfBirth = new DateTime(1992, 4, 10),
                Sex = "Female",
                Address = "456 School Rd",
                Phone = "9876543210",
                EmploymentType = "Contract",
                Status = "Active"
            };

            var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            var isValid = System.ComponentModel.DataAnnotations.Validator.TryValidateObject(
                teacher,
                new System.ComponentModel.DataAnnotations.ValidationContext(teacher),
                results,
                validateAllProperties: true);

            Assert.False(isValid);
            Assert.Contains(results, r => r.MemberNames.Contains(nameof(Teacher.Password)));
            Assert.Contains(results, r => r.MemberNames.Contains(nameof(Teacher.ConfirmPassword)));
        }

        [Fact]
        public async Task Details_ExistingTeacher_ReturnsModalPartialView()
        {
            var teacher = new Teacher { TeacherId = 7, EmployeeId = "EMP-007", Name = "Jainil" };
            _mockTeacherRepo.Setup(r => r.GetTeacherByIdAsync(7)).ReturnsAsync(teacher);

            var controller = CreateController();
            var result = await controller.Details(7);

            var partial = Assert.IsType<PartialViewResult>(result);
            Assert.Equal("~/Views/Teacher/_TeacherDetailsModal.cshtml", partial.ViewName);
            var model = Assert.IsType<Teacher>(partial.Model);
            Assert.Equal(7, model.TeacherId);
        }

        [Fact]
        public async Task Details_MissingTeacher_ReturnsNotFound()
        {
            _mockTeacherRepo.Setup(r => r.GetTeacherByIdAsync(999)).ReturnsAsync((Teacher?)null);

            var controller = CreateController();
            var result = await controller.Details(999);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}
