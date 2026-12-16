using AutoMapper;
using Dapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;
using System.Data;

namespace SchoolManagementSystem2.Repository
{
    public class ExamRepository : GenericRepository<Exam>, IExamRepository
    {
        public ExamRepository(DbContext context, IMapper? mapper = null)
            : base(context, mapper)
        {
        }

        public PagedResult<Exam> GetExamDetail(int pageNo, int pageSize)
            => GetExamDetailAsync(pageNo, pageSize).GetAwaiter().GetResult();

        public PagedResult<Exam> GetExamDetail(int pageNo, int pageSize, string? searchTerm)
            => GetExamDetailAsync(pageNo, pageSize, searchTerm).GetAwaiter().GetResult();

        public Task<PagedResult<Exam>> GetExamDetailAsync(int pageNo, int pageSize, string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetExamDetailAsync(pageNo, pageSize);
            }

            const string countSql = @"
                SELECT COUNT(*)
                FROM tblExam
                WHERE ISNULL(IsDelete, 0) = 0
                  AND (
                      Name LIKE @Search ESCAPE '\'
                      OR CONVERT(NVARCHAR(20), Date, 105) LIKE @Search ESCAPE '\'
                      OR CASE Type
                          WHEN 1 THEN 'Final'
                          WHEN 2 THEN 'HalfYearl'
                          WHEN 3 THEN 'Quarterly'
                          WHEN 4 THEN 'Monthly'
                          WHEN 5 THEN 'Weekly'
                          ELSE CAST(Type AS NVARCHAR(20))
                      END LIKE @Search ESCAPE '\'
                  );";

            const string dataSql = @"
                WITH FilteredExams AS (
                    SELECT
                        ROW_NUMBER() OVER (ORDER BY ExamId DESC) AS RowNumber,
                        ExamId, Date, Name, Type
                    FROM tblExam
                    WHERE ISNULL(IsDelete, 0) = 0
                      AND (
                          Name LIKE @Search ESCAPE '\'
                          OR CONVERT(NVARCHAR(20), Date, 105) LIKE @Search ESCAPE '\'
                          OR CASE Type
                              WHEN 1 THEN 'Final'
                              WHEN 2 THEN 'HalfYearl'
                              WHEN 3 THEN 'Quarterly'
                              WHEN 4 THEN 'Monthly'
                              WHEN 5 THEN 'Weekly'
                              ELSE CAST(Type AS NVARCHAR(20))
                          END LIKE @Search ESCAPE '\'
                      )
                )
                SELECT ExamId, Date, Name, Type
                FROM FilteredExams
                WHERE RowNumber BETWEEN ((@PageNumber - 1) * @RowsOfPage + 1) AND (@PageNumber * @RowsOfPage)
                ORDER BY RowNumber;";

            return SearchPagedAsync<ExamDbRecord>(countSql, dataSql, searchTerm, pageNo, pageSize, "Exam");
        }

        public Task<PagedResult<Exam>> GetExamDetailAsync(int pageNo, int pageSize)
            => GetPagedListAsync<ExamDbRecord>("GetExamList", pageNo, pageSize, "Exam");

        public Exam? GetExamById(int? id)
            => GetExamByIdAsync(id).GetAwaiter().GetResult();

        public Task<Exam?> GetExamByIdAsync(int? id)
            => GetByIdAsync<ExamDbRecord>("GetExamById", "@ExamId", id);

        public int InsertUpdateExam(Exam E)
            => InsertUpdateExamAsync(E).GetAwaiter().GetResult();

        public Task<int> InsertUpdateExamAsync(Exam E)
        {
            var dp = new DynamicParameters();
            dp.Add("@ExamId", E.ExamId);
            dp.Add("@Date", E.Date == default ? null : E.Date);
            dp.Add("@Name", E.Name);
            dp.Add("@Type", E.Type);
            dp.Add("@UserId", E.ModifiedBy != 0 ? E.ModifiedBy : E.CreatedBy);
            dp.Add("@ReturnId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return InsertUpdateAsync("InsertUpdateExam", dp, outputParamName: "@ReturnId");
        }

        public int DeleteExam(int? id)
            => DeleteExamAsync(id).GetAwaiter().GetResult();

        public Task<int> DeleteExamAsync(int? id)
            => DeleteAsync("DeleteExam", "@ExamId", id);

        public List<Exam> GetExamByType()
            => GetExamByTypeAsync().GetAwaiter().GetResult();

        public Task<List<Exam>> GetExamByTypeAsync()
            => SelectAllAsync<ExamDbRecord>("GetExamByType");
    }
}
