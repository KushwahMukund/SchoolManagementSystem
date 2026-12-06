using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using SchoolManagementSystem2.API.Controllers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using Xunit;

namespace SchoolManagementSystem.Tests
{
    public class StudentsApiControllerTests
    {
        private readonly Mock<IStudentRepository> _mockStudentRepo = new();
        private readonly Mock<ILogger<StudentsController>> _mockLogger = new();

        private StudentsController CreateController()
        {
            return new StudentsController(_mockStudentRepo.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetStudents_ReturnsOkWithPagedList()
        {
            // Arrange
            var paged = new PagedResult<Student>
            {
                Results = new List<Student> { new() { StudentId = 1, Name = "Alice" } },
                TotalRecords = 1
            };
            _mockStudentRepo.Setup(r => r.GetStudentListAsync(1, 10, 0)).ReturnsAsync(paged);

            var controller = CreateController();

            // Act
            var actionResult = await controller.GetStudents(1, 10);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            var data = Assert.IsType<PagedResult<Student>>(okResult.Value);
            Assert.Single(data.Results);
        }

        [Fact]
        public async Task GetStudentById_WhenFound_ReturnsOkWithStudent()
        {
            // Arrange
            var student = new Student { StudentId = 10, Name = "Daniel" };
            _mockStudentRepo.Setup(r => r.GetStudentByIdAsync(10)).ReturnsAsync(student);

            var controller = CreateController();

            // Act
            var actionResult = await controller.GetStudentById(10);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            var returnedStudent = Assert.IsType<Student>(okResult.Value);
            Assert.Equal("Daniel", returnedStudent.Name);
        }

        [Fact]
        public async Task GetStudentById_WhenNotFound_ReturnsNotFound()
        {
            // Arrange
            _mockStudentRepo.Setup(r => r.GetStudentByIdAsync(99)).ReturnsAsync((Student?)null);

            var controller = CreateController();

            // Act
            var actionResult = await controller.GetStudentById(99);

            // Assert
            Assert.IsType<NotFoundObjectResult>(actionResult);
        }

        [Fact]
        public async Task CreateOrUpdate_WhenDuplicateEmail_ReturnsConflict()
        {
            // Arrange
            var student = new Student { StudentId = 0, Email = "dup@school.com" };
            _mockStudentRepo.Setup(r => r.InsertUpdateStudentAsync(student)).ReturnsAsync(1); // 1 = duplicate

            var controller = CreateController();

            // Act
            var actionResult = await controller.CreateOrUpdateStudent(student);

            // Assert
            Assert.IsType<ConflictObjectResult>(actionResult);
        }

        [Fact]
        public async Task DeleteStudent_WhenFound_ReturnsNoContent()
        {
            // Arrange
            _mockStudentRepo.Setup(r => r.DeleteStudentAsync(5)).ReturnsAsync(1);

            var controller = CreateController();

            // Act
            var actionResult = await controller.DeleteStudent(5);

            // Assert
            Assert.IsType<NoContentResult>(actionResult);
        }
    }
}
