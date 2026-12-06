using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using SchoolManagementSystem2.Controllers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Export;
using Xunit;

namespace SchoolManagementSystem.Tests
{
    public class SubjectControllerTests
    {
        private readonly Mock<ISubjectRepository> _mockSubjectRepo = new();
        private readonly Mock<IExcelExportService> _mockExportService = new();

        private SubjectController CreateController()
        {
            var controller = new SubjectController(
                _mockSubjectRepo.Object,
                _mockExportService.Object);

            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };
            controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());

            return controller;
        }

        [Fact]
        public async Task Index_WithoutSearch_CallsDefaultPagedList()
        {
            // Arrange
            var expected = new PagedResult<Subject>
            {
                Results = new List<Subject> { new() { SubjectId = 1, Name = "Science", Grade = 10 } },
                TotalRecords = 1,
                CurrentPage = 1,
                TotalPages = 1
            };

            _mockSubjectRepo.Setup(r => r.GetSubjectListAsync(1, 10)).ReturnsAsync(expected);
            var controller = CreateController();

            // Act
            var result = await controller.Index(1, null, null);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<PagedResult<Subject>>(viewResult.Model);
            Assert.Single(model.Results);
            _mockSubjectRepo.Verify(r => r.GetSubjectListAsync(1, 10), Times.Once);
        }

        [Fact]
        public async Task Index_WithSearchTerm_CallsFilteredPagedList()
        {
            // Arrange
            var expected = new PagedResult<Subject>
            {
                Results = new List<Subject> { new() { SubjectId = 13, Name = "Science", Grade = 10, Description = "Indian Science" } },
                TotalRecords = 1,
                CurrentPage = 1,
                TotalPages = 1
            };

            _mockSubjectRepo.Setup(r => r.GetSubjectListAsync(1, 10, "Sci")).ReturnsAsync(expected);
            var controller = CreateController();

            // Act
            var result = await controller.Index(1, null, "  Sci  ");

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<PagedResult<Subject>>(viewResult.Model);
            Assert.Single(model.Results);
            Assert.Equal("Sci", controller.ViewBag.SearchTerm);
            _mockSubjectRepo.Verify(r => r.GetSubjectListAsync(1, 10, "Sci"), Times.Once);
        }

        [Fact]
        public async Task Search_WithSearchTerm_ReturnsPartialViewWithFilteredSubjects()
        {
            // Arrange
            var expected = new PagedResult<Subject>
            {
                Results = new List<Subject> { new() { SubjectId = 10, Name = "Maths", Grade = 10, Description = "mathamatics" } },
                TotalRecords = 1,
                CurrentPage = 2,
                TotalPages = 2
            };

            _mockSubjectRepo.Setup(r => r.GetSubjectListAsync(2, 10, "Maths")).ReturnsAsync(expected);
            var controller = CreateController();

            // Act
            var result = await controller.Search("Maths", 2);

            // Assert
            Assert.Equal("~/Views/Subject/_SubjectTable.cshtml", result.ViewName);
            var model = Assert.IsAssignableFrom<PagedResult<Subject>>(result.Model);
            Assert.Single(model.Results);
            Assert.Equal("Maths", model.Results[0].Name);
            _mockSubjectRepo.Verify(r => r.GetSubjectListAsync(2, 10, "Maths"), Times.Once);
        }

        [Fact]
        public async Task Search_WithWhitespace_FallsBackToUnfilteredList()
        {
            // Arrange
            var expected = new PagedResult<Subject>
            {
                Results = new List<Subject>
                {
                    new() { SubjectId = 1, Name = "Science" },
                    new() { SubjectId = 2, Name = "Hindi" }
                },
                TotalRecords = 2,
                CurrentPage = 1,
                TotalPages = 1
            };

            _mockSubjectRepo.Setup(r => r.GetSubjectListAsync(1, 10)).ReturnsAsync(expected);
            var controller = CreateController();

            // Act
            var result = await controller.Search("   ", 1);

            // Assert
            Assert.Equal("~/Views/Subject/_SubjectTable.cshtml", result.ViewName);
            var model = Assert.IsAssignableFrom<PagedResult<Subject>>(result.Model);
            Assert.Equal(2, model.Results.Count);
            _mockSubjectRepo.Verify(r => r.GetSubjectListAsync(1, 10), Times.Once);
        }

        [Fact]
        public async Task Create_Get_NewSubject_DefaultsSubjectTypeAndStatus()
        {
            var controller = CreateController();

            var result = await controller.Create((int?)null);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<Subject>(viewResult.Model);
            Assert.Equal("Core", model.SubjectType);
            Assert.Equal("Active", model.Status);
        }

        [Fact]
        public async Task Create_Post_ValidSubjectWithCodeTypeStatus_SavesAndRedirects()
        {
            var subject = new Subject
            {
                SubjectCode = "PHY101",
                Name = "Physics",
                Grade = 10,
                SubjectType = "Optional",
                Status = "Inactive",
                Description = "Applied Physics"
            };
            _mockSubjectRepo.Setup(r => r.InsertUpdateSubjectAsync(subject)).ReturnsAsync(1);

            var controller = CreateController();
            var result = await controller.Create(subject);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(SubjectController.Index), redirect.ActionName);
            _mockSubjectRepo.Verify(r => r.InsertUpdateSubjectAsync(subject), Times.Once);
        }

        [Fact]
        public async Task Create_Post_InvalidSubjectTypeOrStatus_ReturnsViewWithErrors()
        {
            var subject = new Subject
            {
                SubjectCode = "BIO101",
                Name = "Biology",
                Grade = 10,
                SubjectType = "InvalidType",
                Status = "UnknownStatus",
                Description = "Bio"
            };

            var controller = CreateController();
            var result = await controller.Create(subject);

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.False(controller.ModelState.IsValid);
            Assert.True(controller.ModelState.ContainsKey(nameof(Subject.SubjectType)));
            Assert.True(controller.ModelState.ContainsKey(nameof(Subject.Status)));
            _mockSubjectRepo.Verify(r => r.InsertUpdateSubjectAsync(It.IsAny<Subject>()), Times.Never);
        }

        [Fact]
        public async Task Create_Post_WhitespaceSubjectCode_ReturnsViewWithError()
        {
            var subject = new Subject
            {
                SubjectCode = "   ",
                Name = "Biology",
                Grade = 10,
                SubjectType = "Core",
                Status = "Active",
                Description = "Bio"
            };

            var controller = CreateController();
            var result = await controller.Create(subject);

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.False(controller.ModelState.IsValid);
            Assert.True(controller.ModelState.ContainsKey(nameof(Subject.SubjectCode)));
            _mockSubjectRepo.Verify(r => r.InsertUpdateSubjectAsync(It.IsAny<Subject>()), Times.Never);
        }

        [Fact]
        public async Task Create_Post_DuplicateSubjectCode_ReturnsViewWithDuplicateError()
        {
            var subject = new Subject
            {
                SubjectCode = "SK012",
                Name = "Special Hindi",
                Grade = 12,
                SubjectType = "Core",
                Status = "Active",
                Description = "Duplicate code test"
            };
            _mockSubjectRepo.Setup(r => r.InsertUpdateSubjectAsync(subject)).ReturnsAsync(-2);

            var controller = CreateController();
            var result = await controller.Create(subject);

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.False(controller.ModelState.IsValid);
            Assert.True(controller.ModelState.ContainsKey(nameof(Subject.SubjectCode)));
            Assert.Equal("Subject Code already exists.", controller.TempData["Messages"]);
        }
    }
}
