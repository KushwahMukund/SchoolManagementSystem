using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Extensions
{
    public static class PagingExtensions
    {
        public static PagedResult<TSource> GetPaged<TSource>(
            this List<TSource> sources,
            int totalRecords,
            int page,
            int pageSize,
            string searchString
            ) where TSource : class
        {
            var result = new PagedResult<TSource>();
            result.CurrentPage = page;
            result.PageSize = pageSize;
            result.SearchString = searchString;
            result.TotalRecords = totalRecords;
            var pageCount = (double)result.TotalRecords / pageSize;
            result.TotalPages = (int)Math.Ceiling(pageCount);
            result.Results = sources;
            return result;
        }
    }
}
