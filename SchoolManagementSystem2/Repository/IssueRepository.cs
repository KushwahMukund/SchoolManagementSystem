using AutoMapper;
using Dapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;
using System.Data;

namespace SchoolManagementSystem2.Repository
{
    public class IssueRepository : GenericRepository<Issue>, IIssueRepository
    {
        public IssueRepository(DbContext context, IMapper? mapper = null)
            : base(context, mapper)
        {
        }

        public int InsertUpdateIssue(Issue S)
            => InsertUpdateIssueAsync(S).GetAwaiter().GetResult();

        public Task<int> InsertUpdateIssueAsync(Issue S)
        {
            var dp = new DynamicParameters();
            dp.Add("@IssueId", S.IssueId);
            dp.Add("@STUDENTID", S.StudentId);
            dp.Add("@TYPE", S.Type);
            dp.Add("@DETAILS", S.Details);
            dp.Add("@ISRESOLVE", S.IsResolved);
            dp.Add("@USERID", S.CreatedBy);
            dp.Add("@ReturnId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return InsertUpdateAsync("InsertUpdateIssue", dp, outputParamName: "@ReturnId");
        }

        public PagedResult<Issue> GetIssueList(int pageNo, int pageSize)
            => GetIssueListAsync(pageNo, pageSize).GetAwaiter().GetResult();

        public PagedResult<Issue> GetIssueList(int pageNo, int pageSize, string? searchTerm)
            => GetIssueListAsync(pageNo, pageSize, searchTerm).GetAwaiter().GetResult();

        public Task<PagedResult<Issue>> GetIssueListAsync(int pageNo, int pageSize, string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetIssueListAsync(pageNo, pageSize);
            }

            const string countSql = @"
                SELECT COUNT(*)
                FROM tblIssue i
                INNER JOIN tblStudent s ON i.StudentId = s.StudentId
                WHERE ISNULL(i.IsDelete, 0) = 0
                  AND (
                      s.Name LIKE @Search ESCAPE '\'
                      OR i.Type LIKE @Search ESCAPE '\'
                      OR CASE WHEN i.IsResolve = 1 THEN 'Yes' ELSE 'No' END LIKE @Search ESCAPE '\'
                  );";

            const string dataSql = @"
                WITH FilteredIssues AS (
                    SELECT
                        ROW_NUMBER() OVER (ORDER BY i.IssueId DESC) AS RowNumber,
                        i.IssueId,
                        s.Name,
                        i.Type,
                        i.IsResolve
                    FROM tblIssue i
                    INNER JOIN tblStudent s ON i.StudentId = s.StudentId
                    WHERE ISNULL(i.IsDelete, 0) = 0
                      AND (
                          s.Name LIKE @Search ESCAPE '\'
                          OR i.Type LIKE @Search ESCAPE '\'
                          OR CASE WHEN i.IsResolve = 1 THEN 'Yes' ELSE 'No' END LIKE @Search ESCAPE '\'
                      )
                )
                SELECT IssueId, Name, Type, IsResolve
                FROM FilteredIssues
                WHERE RowNumber BETWEEN ((@PageNumber - 1) * @RowsOfPage + 1) AND (@PageNumber * @RowsOfPage)
                ORDER BY RowNumber;";

            return SearchPagedAsync<IssueDbRecord>(countSql, dataSql, searchTerm, pageNo, pageSize, "Issue");
        }

        public Task<PagedResult<Issue>> GetIssueListAsync(int pageNo, int pageSize)
            => GetPagedListAsync<IssueDbRecord>("GetIssueList", pageNo, pageSize, "Issue");

        public Issue? GetIssueById(int? id)
            => GetIssueByIdAsync(id).GetAwaiter().GetResult();

        public Task<Issue?> GetIssueByIdAsync(int? id)
            => GetByIdAsync<IssueDbRecord>("GetIssueById", "@IssueId", id);

        public int DeleteIssue(int? id)
            => DeleteIssueAsync(id).GetAwaiter().GetResult();

        public Task<int> DeleteIssueAsync(int? id)
            => DeleteAsync("DeleteIssue", "@IssueId", id);

        public List<Issue> GetIssue()
            => GetIssueAsync().GetAwaiter().GetResult();

        public Task<List<Issue>> GetIssueAsync()
            => SelectAllAsync<IssueDbRecord>("GetIssue");
    }
}
