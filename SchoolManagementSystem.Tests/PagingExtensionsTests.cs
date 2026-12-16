using SchoolManagementSystem2.Extensions;
using Xunit;

namespace SchoolManagementSystem.Tests
{
    public class PagingExtensionsTests
    {
        [Fact]
        public void GetPaged_CalculatesTotalPagesCorrectly()
        {
            // Arrange
            var items = new List<string> { "A", "B", "C" };
            int totalRecords = 25;
            int pageSize = 10;
            int pageNo = 1;

            // Act
            var result = items.GetPaged(totalRecords, pageNo, pageSize, "");

            // Assert
            Assert.Equal(3, result.TotalPages);
            Assert.Equal(1, result.CurrentPage);
            Assert.Equal(25, result.TotalRecords);
            Assert.Equal(items, result.Results);
        }

        [Fact]
        public void GetPaged_HandlesExactDivision()
        {
            var items = new List<string> { "Item1", "Item2" };
            var result = items.GetPaged(20, 1, 10, "");

            Assert.Equal(2, result.TotalPages);
        }

        [Fact]
        public void GetPaged_WithZeroRecords_ReturnsZeroPages()
        {
            var items = new List<string>();
            var result = items.GetPaged(0, 1, 10, "");

            Assert.Equal(0, result.TotalPages);
            Assert.Empty(result.Results);
        }
    }
}
