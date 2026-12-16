using AutoMapper;
using Dapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;
using System.Data;

namespace SchoolManagementSystem2.Repository
{
    public class BroadCastRepository : GenericRepository<BroadCast>, IBroadCastRepository
    {
        public BroadCastRepository(DbContext dbContext, IMapper? mapper = null)
            : base(dbContext, mapper)
        {
        }

        public int InsertUpdateBroadCast(BroadCast Bc)
            => InsertUpdateBroadCastAsync(Bc).GetAwaiter().GetResult();

        public Task<int> InsertUpdateBroadCastAsync(BroadCast Bc)
        {
            var dp = new DynamicParameters();
            dp.Add("@BroadCastId", Bc.BroadCastId);
            dp.Add("@Message", Bc.Message);
            dp.Add("@IsTeacher", Bc.IsTeacher);
            dp.Add("@IsStudent", Bc.IsStudent);
            dp.Add("@Priority", Bc.Priority);
            dp.Add("@StartDate", Bc.StartDate == default ? DateTime.Today : Bc.StartDate);
            dp.Add("@EndDate", Bc.EndDate == default ? DateTime.Today : Bc.EndDate);
            dp.Add("@UserId", Bc.ModifiedBy != 0 ? Bc.ModifiedBy : Bc.CreatedBy);
            dp.Add("@ReturnId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return InsertUpdateAsync("InsertBroadCast", dp, outputParamName: "@ReturnId");
        }

        public List<BroadCast> GetBroadCastMessage()
            => GetBroadCastMessageAsync().GetAwaiter().GetResult();

        public Task<List<BroadCast>> GetBroadCastMessageAsync()
            => SelectAllAsync<BroadCastDbRecord>("GetBroadCastMessage", suppressErrors: true);

        public PagedResult<BroadCast> GetBroadCastList(int pageNo, int PageSize)
            => GetBroadCastListAsync(pageNo, PageSize).GetAwaiter().GetResult();

        public PagedResult<BroadCast> GetBroadCastList(int pageNo, int pageSize, string? searchTerm)
            => GetBroadCastListAsync(pageNo, pageSize, searchTerm).GetAwaiter().GetResult();

        public Task<PagedResult<BroadCast>> GetBroadCastListAsync(int pageNo, int pageSize, string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetBroadCastListAsync(pageNo, pageSize);
            }

            const string countSql = @"
                SELECT COUNT(*)
                FROM tblBroadCast
                WHERE ISNULL(IsDelete, 0) = 0
                  AND (
                      Message LIKE @Search ESCAPE '\'
                      OR CASE Priority
                          WHEN 1 THEN 'High'
                          WHEN 2 THEN 'Medium'
                          WHEN 3 THEN 'Low'
                          ELSE CAST(Priority AS NVARCHAR(20))
                      END LIKE @Search ESCAPE '\'
                  );";

            const string dataSql = @"
                WITH FilteredBroadCasts AS (
                    SELECT
                        ROW_NUMBER() OVER (ORDER BY BroadCastId DESC) AS RowNumber,
                        BroadCastId, Message, IsTeacher, IsStudent, Priority, StartDate, EndDate
                    FROM tblBroadCast
                    WHERE ISNULL(IsDelete, 0) = 0
                      AND (
                          Message LIKE @Search ESCAPE '\'
                          OR CASE Priority
                              WHEN 1 THEN 'High'
                              WHEN 2 THEN 'Medium'
                              WHEN 3 THEN 'Low'
                              ELSE CAST(Priority AS NVARCHAR(20))
                          END LIKE @Search ESCAPE '\'
                      )
                )
                SELECT BroadCastId, Message, IsTeacher, IsStudent, Priority, StartDate, EndDate
                FROM FilteredBroadCasts
                WHERE RowNumber BETWEEN ((@PageNumber - 1) * @RowsOfPage + 1) AND (@PageNumber * @RowsOfPage)
                ORDER BY RowNumber;";

            return SearchPagedAsync<BroadCastDbRecord>(countSql, dataSql, searchTerm, pageNo, pageSize, "BroadCast");
        }

        public Task<PagedResult<BroadCast>> GetBroadCastListAsync(int pageNo, int pageSize)
            => GetPagedListAsync<BroadCastDbRecord>("GetBroadCastList", pageNo, pageSize, "BroadCast");

        public BroadCast? GetBroadById(int? id)
            => GetBroadByIdAsync(id).GetAwaiter().GetResult();

        public async Task<BroadCast?> GetBroadByIdAsync(int? id)
        {
            var bc = await GetByIdAsync<BroadCastDbRecord>("GetBroadById", "@BroadCastId", id);
            if (bc != null)
            {
                if (bc.StartDate == default) bc.StartDate = DateTime.Today;
                if (bc.EndDate == default) bc.EndDate = DateTime.Today;
            }
            return bc;
        }

        public int DeleteBroadCast(int? id)
            => DeleteBroadCastAsync(id).GetAwaiter().GetResult();

        public Task<int> DeleteBroadCastAsync(int? id)
            => DeleteAsync("DeleteBroadCast", "@BroadCastId", id);
    }
}
