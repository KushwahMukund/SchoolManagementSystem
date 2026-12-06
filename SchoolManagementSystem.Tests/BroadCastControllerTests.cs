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
    public class BroadCastControllerTests
    {
        private readonly Mock<IBroadCastRepository> _mockRepo = new();

        private BroadCastController CreateController()
        {
            var controller = new BroadCastController(_mockRepo.Object);
            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
            return controller;
        }

        [Fact]
        public async Task Create_Get_NewBroadCast_DefaultsStartAndEndDateToToday()
        {
            var controller = CreateController();

            var result = await controller.Create((int?)null);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<BroadCast>(viewResult.Model);
            Assert.Equal(DateTime.Today, model.StartDate.Date);
            Assert.Equal(DateTime.Today, model.EndDate.Date);
        }

        [Fact]
        public async Task Create_Get_ExistingBroadCast_PreservesSavedDates()
        {
            var savedStart = new DateTime(2026, 12, 10);
            var savedEnd = new DateTime(2026, 12, 15);
            _mockRepo.Setup(r => r.GetBroadByIdAsync(5)).ReturnsAsync(new BroadCast
            {
                BroadCastId = 5,
                Message = "Notice",
                Priority = 1,
                StartDate = savedStart,
                EndDate = savedEnd
            });

            var controller = CreateController();
            var result = await controller.Create(5);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<BroadCast>(viewResult.Model);
            Assert.Equal(savedStart, model.StartDate);
            Assert.Equal(savedEnd, model.EndDate);
        }

        [Fact]
        public async Task Create_Post_ValidDates_SavesAndRedirects()
        {
            var bc = new BroadCast
            {
                Message = "School Event",
                Priority = 1,
                IsTeacher = true,
                IsStudent = true,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(3)
            };
            _mockRepo.Setup(r => r.InsertUpdateBroadCastAsync(bc)).ReturnsAsync(1);

            var controller = CreateController();
            var result = await controller.Create(bc);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(BroadCastController.Index), redirect.ActionName);
            _mockRepo.Verify(r => r.InsertUpdateBroadCastAsync(bc), Times.Once);
        }

        [Fact]
        public async Task Create_Post_EndDateBeforeStartDate_ReturnsViewWithError()
        {
            var bc = new BroadCast
            {
                Message = "Invalid Range",
                Priority = 1,
                StartDate = DateTime.Today.AddDays(2),
                EndDate = DateTime.Today
            };

            var controller = CreateController();
            var result = await controller.Create(bc);

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.False(controller.ModelState.IsValid);
            Assert.True(controller.ModelState.ContainsKey(nameof(BroadCast.EndDate)));
            _mockRepo.Verify(r => r.InsertUpdateBroadCastAsync(It.IsAny<BroadCast>()), Times.Never);
        }

        [Fact]
        public async Task Create_Post_PastStartOrEndDate_ReturnsViewWithError()
        {
            var bc = new BroadCast
            {
                Message = "Past Date Notice",
                Priority = 1,
                StartDate = DateTime.Today.AddDays(-1),
                EndDate = DateTime.Today.AddDays(-1)
            };

            var controller = CreateController();
            var result = await controller.Create(bc);

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.False(controller.ModelState.IsValid);
            Assert.True(controller.ModelState.ContainsKey(nameof(BroadCast.StartDate)));
            Assert.True(controller.ModelState.ContainsKey(nameof(BroadCast.EndDate)));
            _mockRepo.Verify(r => r.InsertUpdateBroadCastAsync(It.IsAny<BroadCast>()), Times.Never);
        }
    }
}
