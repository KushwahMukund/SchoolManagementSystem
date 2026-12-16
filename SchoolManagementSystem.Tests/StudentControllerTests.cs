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
    public class StudentControllerTests
    {
        private readonly Mock<IStudentRepository> _mockStudentRepo = new();
        private readonly Mock<IExcelExportService> _mockExportService = new();
        private readonly Mock<ILogger<StudentController>> _mockLogger = new();

        private StudentController CreateController()
        {
            var controller = new StudentController(
                _mockStudentRepo.Object,
                _mockExportService.Object,
                _mockLogger.Object);

            var httpContext = new DefaultHttpContext();
            var tempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };
            controller.TempData = tempData;

            return controller;
        }

        [Fact]
        public async Task Index_ReturnsViewWithStudents()
        {
            // Arrange
            var expectedList = new PagedResult<Student>
            {
                Results = new List<Student> { new() { StudentId = 1, Name = "John Doe" } },
                TotalRecords = 1,
                CurrentPage = 1,
                TotalPages = 1
            };

            _mockStudentRepo
                .Setup(r => r.GetStudentListAsync(1, 10, 0))
                .ReturnsAsync(expectedList);

            var controller = CreateController();

            // Act
            var result = await controller.Index(1, null);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<PagedResult<Student>>(viewResult.Model);
            Assert.Single(model.Results);
            Assert.Equal("Student", model.ControllerName);
            Assert.Equal("Index", model.ActionName);
        }

        [Fact]
        public async Task Create_Get_WithExistingId_ReturnsStudentView()
        {
            // Arrange
            var student = new Student { StudentId = 5, Name = "Alice", Email = "alice@school.com" };
            _mockStudentRepo.Setup(r => r.GetStudentByIdAsync(5)).ReturnsAsync(student);

            var controller = CreateController();

            // Act
            var result = await controller.Create(5);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<Student>(viewResult.Model);
            Assert.Equal("Alice", model.Name);
        }

        [Fact]
        public async Task Create_Get_WithNonExistingId_RedirectsToIndexWithErrorMessage()
        {
            // Arrange
            _mockStudentRepo.Setup(r => r.GetStudentByIdAsync(999)).ReturnsAsync((Student?)null);

            var controller = CreateController();

            // Act
            var result = await controller.Create(999);

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(StudentController.Index), redirectResult.ActionName);
            Assert.Equal("Student not found.", controller.TempData["Messages"]);
        }

        [Fact]
        public async Task Create_Post_WithInvalidModel_ReturnsViewWithSameStudent()
        {
            // Arrange
            var controller = CreateController();
            controller.ModelState.AddModelError("Name", "Name is required");
            var invalidStudent = new Student { StudentId = 0, Email = "invalid" };

            // Act
            var result = await controller.Create(invalidStudent);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Same(invalidStudent, viewResult.Model);
            _mockStudentRepo.Verify(r => r.InsertUpdateStudentAsync(It.IsAny<Student>()), Times.Never);
        }

        [Fact]
        public async Task Create_Post_WithDuplicateEmail_ReturnsViewWithError()
        {
            // Arrange
            var student = new Student { StudentId = 0, Name = "Bob", Email = "bob@school.com" };
            _mockStudentRepo.Setup(r => r.InsertUpdateStudentAsync(student)).ReturnsAsync(1); // 1 = Duplicate

            var controller = CreateController();

            // Act
            var result = await controller.Create(student);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal("Email address already exists.", controller.TempData["Messages"]);
        }

        [Fact]
        public async Task Create_Post_Successful_RedirectsToIndex()
        {
            // Arrange
            var student = new Student { StudentId = 0, Name = "Charlie", Email = "charlie@school.com" };
            _mockStudentRepo.Setup(r => r.InsertUpdateStudentAsync(student)).ReturnsAsync(0); // 0 = Success

            var controller = CreateController();

            // Act
            var result = await controller.Create(student);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(StudentController.Index), redirect.ActionName);
        }

        [Fact]
        public async Task Delete_WithValidId_InvokesRepositoryAndRedirects()
        {
            // Arrange
            _mockStudentRepo.Setup(r => r.DeleteStudentAsync(7)).ReturnsAsync(1);
            var controller = CreateController();

            // Act
            var result = await controller.Delete(7);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(StudentController.Index), redirect.ActionName);
            _mockStudentRepo.Verify(r => r.DeleteStudentAsync(7), Times.Once);
        }

        [Fact]
        public async Task DeleteConfirmed_WithValidId_DeletesAndRedirects()
        {
            // Arrange
            _mockStudentRepo.Setup(r => r.DeleteStudentAsync(10)).ReturnsAsync(1);
            var controller = CreateController();

            // Act
            var result = await controller.DeleteConfirmed(10);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(StudentController.Index), redirect.ActionName);
            _mockStudentRepo.Verify(r => r.DeleteStudentAsync(10), Times.Once);
        }

        [Fact]
        public async Task Export_ReturnsExcelFileResult()
        {
            // Arrange
            var students = new List<Student> { new() { StudentId = 1, Name = "John" } };
            _mockStudentRepo.Setup(r => r.GetStudentNameAsync()).ReturnsAsync(students);
            var fakeBytes = new byte[] { 1, 2, 3, 4, 5 };
            _mockExportService
                .Setup(s => s.ExportToExcel(students, "Student Record", It.IsAny<Dictionary<string, Func<Student, object?>>>()))
                .Returns(fakeBytes);

            var controller = CreateController();

            // Act
            var result = await controller.Export();

            // Assert
            var fileResult = Assert.IsType<FileContentResult>(result);
            Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileResult.ContentType);
            Assert.Equal("StudentRecord.xlsx", fileResult.FileDownloadName);
            Assert.Equal(fakeBytes, fileResult.FileContents);
        }

        [Fact]
        public async Task Details_ExistingStudent_ReturnsModalPartialView()
        {
            var student = new Student { StudentId = 3, AdmissionNumber = "ADM-003", Name = "Bella" };
            _mockStudentRepo.Setup(r => r.GetStudentByIdAsync(3)).ReturnsAsync(student);

            var controller = CreateController();
            var result = await controller.Details(3);

            var partial = Assert.IsType<PartialViewResult>(result);
            Assert.Equal("~/Views/Student/_StudentDetailsModal.cshtml", partial.ViewName);
            var model = Assert.IsType<Student>(partial.Model);
            Assert.Equal("ADM-003", model.AdmissionNumber);
        }

        [Fact]
        public async Task Details_MissingStudent_ReturnsNotFound()
        {
            _mockStudentRepo.Setup(r => r.GetStudentByIdAsync(999)).ReturnsAsync((Student?)null);

            var controller = CreateController();
            var result = await controller.Details(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Create_Post_DuplicateAdmissionNumber_ReturnsViewWithError()
        {
            var student = new Student
            {
                StudentId = 0,
                AdmissionNumber = "ADM-001",
                Name = "Bob",
                Email = "bob@school.com",
                StudentStatus = "Active"
            };
            _mockStudentRepo.Setup(r => r.InsertUpdateStudentAsync(student)).ReturnsAsync(2);

            var controller = CreateController();
            var result = await controller.Create(student);

            Assert.IsType<ViewResult>(result);
            Assert.False(controller.ModelState.IsValid);
            Assert.True(controller.ModelState.ContainsKey(nameof(Student.AdmissionNumber)));
            Assert.Equal("Admission Number already exists.", controller.TempData["Messages"]);
        }

        [Fact]
        public async Task Create_Post_InvalidStudentStatusOrBloodGroup_ReturnsViewWithErrors()
        {
            var student = new Student
            {
                StudentId = 0,
                AdmissionNumber = "ADM-010",
                Name = "Bob",
                Email = "bob@school.com",
                StudentStatus = "Suspended",
                BloodGroup = "Z+"
            };

            var controller = CreateController();
            var result = await controller.Create(student);

            Assert.IsType<ViewResult>(result);
            Assert.False(controller.ModelState.IsValid);
            Assert.True(controller.ModelState.ContainsKey(nameof(Student.StudentStatus)));
            Assert.True(controller.ModelState.ContainsKey(nameof(Student.BloodGroup)));
            _mockStudentRepo.Verify(r => r.InsertUpdateStudentAsync(It.IsAny<Student>()), Times.Never);
        }

        [Fact]
        public void StudentModel_ValidatesRequiredAndOptionalFieldsAndEditPassword()
        {
            var validEditStudent = new Student
            {
                StudentId = 4,
                AdmissionNumber = "ADM-004",
                AdmissionDate = new DateTime(2026, 4, 1),
                Class = "Class 10",
                Section = "A",
                RollNumber = "12",
                AcademicYear = "2026-27",
                Name = "Caroline",
                ParentName = "Mr. Caroline",
                Email = "caroline@school.com",
                Password = null,
                ConfirmPassword = null,
                DateOfBirth = new DateTime(2010, 5, 1),
                Sex = "FeMale",
                Address = "101 Oak St",
                Phone = "9876543210",
                FatherPhone = "9876543211",
                EmergencyContact = "9876543212",
                StudentStatus = "Active"
            };

            var editResults = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            var editValid = System.ComponentModel.DataAnnotations.Validator.TryValidateObject(
                validEditStudent,
                new System.ComponentModel.DataAnnotations.ValidationContext(validEditStudent),
                editResults,
                validateAllProperties: true);

            Assert.True(editValid);
            Assert.Empty(editResults);

            validEditStudent.AdmissionNumber = "";
            validEditStudent.EmergencyContact = "";
            var invalidResults = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            var invalidResult = System.ComponentModel.DataAnnotations.Validator.TryValidateObject(
                validEditStudent,
                new System.ComponentModel.DataAnnotations.ValidationContext(validEditStudent),
                invalidResults,
                validateAllProperties: true);

            Assert.False(invalidResult);
            Assert.Contains(invalidResults, r => r.MemberNames.Contains(nameof(Student.AdmissionNumber)));
            Assert.Contains(invalidResults, r => r.MemberNames.Contains(nameof(Student.EmergencyContact)));
        }
    }
}
