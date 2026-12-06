using AutoMapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;
using System.Data;

namespace SchoolManagementSystem2.Repository
{
    public class ResultRepository : GenericRepository<Result>, IResultRepository
    {
        public ResultRepository(DbContext context, IMapper? mapper = null)
            : base(context, mapper)
        {
        }

        public PagedResult<Result> GetResultList(int pageNo, int pageSize)
            => GetResultListAsync(pageNo, pageSize).GetAwaiter().GetResult();

        public PagedResult<Result> GetResultList(int pageNo, int pageSize, string? searchTerm)
            => GetResultListAsync(pageNo, pageSize, searchTerm).GetAwaiter().GetResult();

        public Task<PagedResult<Result>> GetResultListAsync(int pageNo, int pageSize, string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetResultListAsync(pageNo, pageSize);
            }

            const string countSql = @"
                SELECT COUNT(*)
                FROM tblResult tr
                INNER JOIN tblExam te ON tr.ExamId = te.ExamId
                INNER JOIN tblSubject tsub ON tr.SubjectId = tsub.SubjectId
                INNER JOIN tblStudent tstd ON tr.StudentId = tstd.StudentId
                WHERE ISNULL(tr.IsDelete, 0) = 0
                  AND (
                      tstd.Name LIKE @Search ESCAPE '\'
                      OR tsub.Name LIKE @Search ESCAPE '\'
                      OR CAST(tr.Marks AS NVARCHAR(20)) LIKE @Search ESCAPE '\'
                      OR CASE te.Type
                          WHEN 1 THEN 'Final'
                          WHEN 2 THEN 'HalfYearl'
                          WHEN 3 THEN 'Quarterly'
                          WHEN 4 THEN 'Monthly'
                          WHEN 5 THEN 'Weekly'
                          ELSE CAST(te.Type AS NVARCHAR(20))
                      END LIKE @Search ESCAPE '\'
                  );";

            const string dataSql = @"
                WITH FilteredResults AS (
                    SELECT
                        ROW_NUMBER() OVER (ORDER BY tr.ResultId DESC) AS RowNumber,
                        tr.ResultId,
                        te.Type,
                        tsub.Name AS SubjectName,
                        tstd.Name AS StudentName,
                        tr.Marks
                    FROM tblResult tr
                    INNER JOIN tblExam te ON tr.ExamId = te.ExamId
                    INNER JOIN tblSubject tsub ON tr.SubjectId = tsub.SubjectId
                    INNER JOIN tblStudent tstd ON tr.StudentId = tstd.StudentId
                    WHERE ISNULL(tr.IsDelete, 0) = 0
                      AND (
                          tstd.Name LIKE @Search ESCAPE '\'
                          OR tsub.Name LIKE @Search ESCAPE '\'
                          OR CAST(tr.Marks AS NVARCHAR(20)) LIKE @Search ESCAPE '\'
                          OR CASE te.Type
                              WHEN 1 THEN 'Final'
                              WHEN 2 THEN 'HalfYearl'
                              WHEN 3 THEN 'Quarterly'
                              WHEN 4 THEN 'Monthly'
                              WHEN 5 THEN 'Weekly'
                              ELSE CAST(te.Type AS NVARCHAR(20))
                          END LIKE @Search ESCAPE '\'
                      )
                )
                SELECT ResultId, Type, SubjectName, StudentName, Marks
                FROM FilteredResults
                WHERE RowNumber BETWEEN ((@PageNumber - 1) * @RowsOfPage + 1) AND (@PageNumber * @RowsOfPage)
                ORDER BY RowNumber;";

            return SearchPagedAsync<ResultDbRecord>(countSql, dataSql, searchTerm, pageNo, pageSize, "Result");
        }

        public Task<PagedResult<Result>> GetResultListAsync(int pageNo, int pageSize)
            => GetPagedListAsync<ResultDbRecord>("GetResultList", pageNo, pageSize, "Result");

        public int InserUpdateResult(Result R)
            => InserUpdateResultAsync(R).GetAwaiter().GetResult();

        public Task<int> InserUpdateResultAsync(Result R)
            => InsertUpdateAsync("InsertUpdateResult", new
            {
                R.ClassRoomId,
                R.StudentId,
                R.SubjectId,
                R.Marks,
                R.ExamId,
                UserId = R.CreatedBy
            });

        public Result? GetResultById(int? id)
            => GetResultByIdAsync(id).GetAwaiter().GetResult();

        public Task<Result?> GetResultByIdAsync(int? id)
            => GetByIdAsync<ResultDbRecord>("GetResultById", "@ResultId", id);

        public int DeleteResult(int? id)
            => DeleteResultAsync(id).GetAwaiter().GetResult();

        public Task<int> DeleteResultAsync(int? id)
            => DeleteAsync("DeleteResult", "@ResultId", id);

        public List<Result> GetResult()
            => GetResultAsync().GetAwaiter().GetResult();

        public Task<List<Result>> GetResultAsync()
            => SelectAllAsync<ResultDbRecord>("GetResult");

        public List<Result> GetTopperResult()
            => GetTopperResultAsync().GetAwaiter().GetResult();

        public Task<List<Result>> GetTopperResultAsync()
            => SelectAllAsync<ResultDbRecord>("GetTopperResult", suppressErrors: true);

        public List<Result> GetTopperResultById(int? id)
            => GetTopperResultByIdAsync(id).GetAwaiter().GetResult();

        public Task<List<Result>> GetTopperResultByIdAsync(int? id)
            => SelectAllAsync<ResultDbRecord>("GetTopperResultById", new { StudentId = id }, suppressErrors: true);

        public List<Result> GetOverallResultsByExamType(int examType)
            => GetOverallResultsByExamTypeAsync(examType).GetAwaiter().GetResult();

        public async Task<List<Result>> GetOverallResultsByExamTypeAsync(int examType)
        {
            const string query = @"
                SELECT
                    r.ClassRoomId,
                    s.StudentId,
                    s.Name AS StudentName,
                    c.Section,
                    c.Grade,
                    e.Type,
                    MAX(YEAR(COALESCE(e.Date, r.CreatedDate))) AS ExamYear,
                    SUM(r.Marks) AS TotalMarks,
                    AVG(CAST(r.Marks AS FLOAT)) AS Percentage
                FROM tblResult r
                INNER JOIN tblStudent s ON s.StudentId = r.StudentId
                INNER JOIN tblClassRoom c ON c.ClassRoomId = r.ClassRoomId
                INNER JOIN tblExam e ON e.ExamId = r.ExamId
                WHERE ISNULL(r.IsDelete, 0) = 0
                  AND ISNULL(s.IsDelete, 0) = 0
                  AND ISNULL(c.IsDelete, 0) = 0
                  AND ISNULL(e.IsDelete, 0) = 0
                  AND (@ExamType = 0 OR e.Type = @ExamType)
                GROUP BY
                    r.ClassRoomId,
                    s.StudentId,
                    s.Name,
                    c.Section,
                    c.Grade,
                    e.Type
                ORDER BY
                    Percentage DESC,
                    TotalMarks DESC,
                    s.Name ASC;";

            var results = await SelectAllAsync<ResultDbRecord>(
                query,
                new { ExamType = examType },
                CommandType.Text,
                suppressErrors: true);

            for (int i = 0; i < results.Count; i++)
            {
                results[i].Position = i > 0
                    && results[i].Percentage == results[i - 1].Percentage
                    && results[i].TotalMarks == results[i - 1].TotalMarks
                    ? results[i - 1].Position
                    : i + 1;
            }

            return results;
        }

        public List<Result> GetStudentResultDetailByExamType(int studentId, int? examType = null)
            => GetStudentResultDetailByExamTypeAsync(studentId, examType).GetAwaiter().GetResult();

        public Task<List<Result>> GetStudentResultDetailByExamTypeAsync(int studentId, int? examType = null)
        {
            if (studentId <= 0)
            {
                return Task.FromResult(new List<Result>());
            }

            const string query = @"
                SELECT
                    s.StudentId,
                    s.Name AS StudentName,
                    sub.Name AS SubjectName,
                    c.Section,
                    c.Grade,
                    e.Type,
                    e.Name AS ExamName,
                    r.Marks
                FROM tblResult r
                INNER JOIN tblStudent s ON s.StudentId = r.StudentId
                INNER JOIN tblClassRoom c ON c.ClassRoomId = r.ClassRoomId
                INNER JOIN tblSubject sub ON sub.SubjectId = r.SubjectId
                INNER JOIN tblExam e ON e.ExamId = r.ExamId
                WHERE r.StudentId = @StudentId
                  AND ISNULL(r.IsDelete, 0) = 0
                  AND ISNULL(s.IsDelete, 0) = 0
                  AND ISNULL(c.IsDelete, 0) = 0
                  AND ISNULL(e.IsDelete, 0) = 0
                  AND (@ExamType IS NULL OR @ExamType = 0 OR e.Type = @ExamType)
                ORDER BY sub.Name ASC;";

            return SelectAllAsync<ResultDbRecord>(
                query,
                new { StudentId = studentId, ExamType = examType },
                CommandType.Text,
                suppressErrors: true);
        }
    }
}
