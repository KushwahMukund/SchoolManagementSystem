using AutoMapper;
using Dapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;
using System.Data;

namespace SchoolManagementSystem2.Repository
{
    public class TimeTableRepository : GenericRepository<TimeTable>, ITimeTableRepository
    {
        public TimeTableRepository(DbContext context, IMapper? mapper = null)
            : base(context, mapper)
        {
        }

        public PagedResult<TimeTable> GetTimeTableList(int pageNo, int pageSize)
            => GetTimeTableListAsync(pageNo, pageSize).GetAwaiter().GetResult();

        public PagedResult<TimeTable> GetTimeTableList(int pageNo, int pageSize, string? searchTerm)
            => GetTimeTableListAsync(pageNo, pageSize, searchTerm).GetAwaiter().GetResult();

        public Task<PagedResult<TimeTable>> GetTimeTableListAsync(int pageNo, int pageSize, string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetTimeTableListAsync(pageNo, pageSize);
            }

            const string countSql = @"
                SELECT COUNT(*)
                FROM tblTimeTable tt
                INNER JOIN tblSubject s ON tt.SubjectId = s.SubjectId
                INNER JOIN tblTeacher tc ON tt.TeacherId = tc.TeacherId
                WHERE ISNULL(tt.IsDelete, 0) = 0
                  AND (
                      tc.Name LIKE @Search ESCAPE '\'
                      OR tt.Day LIKE @Search ESCAPE '\'
                      OR tt.Time LIKE @Search ESCAPE '\'
                      OR s.Name LIKE @Search ESCAPE '\'
                  );";

            const string dataSql = @"
                WITH FilteredTimeTables AS (
                    SELECT
                        ROW_NUMBER() OVER (ORDER BY tt.TimeTableId DESC) AS RowNumber,
                        tt.TimeTableId,
                        tt.Day,
                        tt.Time,
                        s.Name AS Sname,
                        tc.Name AS Tname
                    FROM tblTimeTable tt
                    INNER JOIN tblSubject s ON tt.SubjectId = s.SubjectId
                    INNER JOIN tblTeacher tc ON tt.TeacherId = tc.TeacherId
                    WHERE ISNULL(tt.IsDelete, 0) = 0
                      AND (
                          tc.Name LIKE @Search ESCAPE '\'
                          OR tt.Day LIKE @Search ESCAPE '\'
                          OR tt.Time LIKE @Search ESCAPE '\'
                          OR s.Name LIKE @Search ESCAPE '\'
                      )
                )
                SELECT TimeTableId, Day, Time, Sname, Tname
                FROM FilteredTimeTables
                WHERE RowNumber BETWEEN ((@PageNumber - 1) * @RowsOfPage + 1) AND (@PageNumber * @RowsOfPage)
                ORDER BY RowNumber;";

            return SearchPagedAsync<TimeTableDbRecord>(countSql, dataSql, searchTerm, pageNo, pageSize, "TimeTable");
        }

        public Task<PagedResult<TimeTable>> GetTimeTableListAsync(int pageNo, int pageSize)
            => GetPagedListAsync<TimeTableDbRecord>("GetTimeTableList", pageNo, pageSize, "TimeTable");

        public int InsertupdateTimeTable(TimeTable Tt)
            => InsertupdateTimeTableAsync(Tt).GetAwaiter().GetResult();

        public Task<int> InsertupdateTimeTableAsync(TimeTable Tt)
        {
            var dp = new DynamicParameters();
            dp.Add("@TimeTableId", Tt.TimeTableId);
            dp.Add("@Day", Tt.Day);
            dp.Add("@SubjectId", Tt.SubjectId);
            dp.Add("@TeacherId", Tt.TeacherId);
            dp.Add("@Time", Tt.Time);
            dp.Add("@UserId", Tt.CreatedBy);
            dp.Add("@ReturnId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            dp.Add("@ReturnDuplicate", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return InsertUpdateAsync("InsertupdateTimeTable", dp, outputParamName: "@ReturnId");
        }

        public TimeTable? GetTimeTableById(int? id)
            => GetTimeTableByIdAsync(id).GetAwaiter().GetResult();

        public Task<TimeTable?> GetTimeTableByIdAsync(int? id)
            => GetByIdAsync<TimeTableDbRecord>("GetTimeTableById", "@TimeTableId", id);

        public int DeleteTimeTableById(int? id)
            => DeleteTimeTableByIdAsync(id).GetAwaiter().GetResult();

        public Task<int> DeleteTimeTableByIdAsync(int? id)
            => DeleteAsync("DeleteTimeTableById", "@TimeTableId", id);

        public List<TimeTable> GetTimeTable()
            => GetTimeTableAsync().GetAwaiter().GetResult();

        public Task<List<TimeTable>> GetTimeTableAsync()
            => SelectAllAsync<TimeTableDbRecord>("GetTimeTable");
    }
}
