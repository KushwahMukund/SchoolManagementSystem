using AutoMapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;

namespace SchoolManagementSystem2.Helpers
{
    public static class SqlSearchHelper
    {
        public static string EscapeLikePattern(string searchTerm)
        {
            string escaped = searchTerm.Trim()
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");
            return $"%{escaped}%";
        }

        public static Task<PagedResult<T>> ExecutePagedSearchAsync<T>(
            DbContext dbContext,
            string countSql,
            string dataSql,
            string searchTerm,
            int pageNo,
            int pageSize,
            string controllerName,
            IMapper? mapper = null) where T : class
        {
            return new GenericRepository<T>(dbContext, mapper).SearchPagedAsync(
                countSql,
                dataSql,
                searchTerm,
                pageNo,
                pageSize,
                controllerName);
        }
    }
}
