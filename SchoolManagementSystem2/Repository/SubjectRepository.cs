using AutoMapper;
using Dapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;
using System.Data;

namespace SchoolManagementSystem2.Repository
{
    public class SubjectRepository : GenericRepository<Subject>, ISubjectRepository
    {
        public SubjectRepository(DbContext context, IMapper? mapper = null)
            : base(context, mapper)
        {
        }

        public PagedResult<Subject> GetSubjectList(int pageNo, int PageSize)
            => GetSubjectListAsync(pageNo, PageSize).GetAwaiter().GetResult();

        public PagedResult<Subject> GetSubjectList(int pageNo, int pageSize, string? searchTerm)
            => GetSubjectListAsync(pageNo, pageSize, searchTerm).GetAwaiter().GetResult();

        public Task<PagedResult<Subject>> GetSubjectListAsync(int pageNo, int pageSize, string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetSubjectListAsync(pageNo, pageSize);
            }

            const string countSql = @"
                SELECT COUNT(*)
                FROM tblSubject
                WHERE ISNULL(IsDelete, 0) = 0
                  AND (
                      ISNULL(SubjectCode, '') LIKE @Search ESCAPE '\'
                      OR Name LIKE @Search ESCAPE '\'
                      OR CAST(Grade AS NVARCHAR(20)) LIKE @Search ESCAPE '\'
                      OR ISNULL(SubjectType, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(Status, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(Description, '') LIKE @Search ESCAPE '\'
                  );";

            const string dataSql = @"
                WITH FilteredSubjects AS (
                    SELECT
                        ROW_NUMBER() OVER (ORDER BY SubjectId DESC) AS RowNumber,
                        SubjectId,
                        SubjectCode,
                        Name,
                        Grade,
                        SubjectType,
                        Status,
                        Description
                    FROM tblSubject
                    WHERE ISNULL(IsDelete, 0) = 0
                      AND (
                          ISNULL(SubjectCode, '') LIKE @Search ESCAPE '\'
                          OR Name LIKE @Search ESCAPE '\'
                          OR CAST(Grade AS NVARCHAR(20)) LIKE @Search ESCAPE '\'
                          OR ISNULL(SubjectType, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(Status, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(Description, '') LIKE @Search ESCAPE '\'
                      )
                )
                SELECT SubjectId, SubjectCode, Name, Grade, SubjectType, Status, Description
                FROM FilteredSubjects
                WHERE RowNumber BETWEEN ((@PageNumber - 1) * @RowsOfPage + 1) AND (@PageNumber * @RowsOfPage)
                ORDER BY RowNumber;";

            return SearchPagedAsync<SubjectDbRecord>(countSql, dataSql, searchTerm, pageNo, pageSize, "Subject");
        }

        public Task<PagedResult<Subject>> GetSubjectListAsync(int pageNo, int pageSize)
            => GetPagedListAsync<SubjectDbRecord>("GetSubjectList", pageNo, pageSize, "Subject");

        public int InsertUpdateSubject(Subject s)
            => InsertUpdateSubjectAsync(s).GetAwaiter().GetResult();

        public Task<int> InsertUpdateSubjectAsync(Subject s)
        {
            var trimmedCode = s.SubjectCode?.Trim();
            if (string.IsNullOrWhiteSpace(trimmedCode))
            {
                return Task.FromResult(-1);
            }

            var dp = new DynamicParameters();
            dp.Add("@SubjectId", s.SubjectId);
            dp.Add("@Name", s.Name);
            dp.Add("@Grade", s.Grade);
            dp.Add("@Description", s.Description);
            dp.Add("@SubjectCode", trimmedCode);
            dp.Add("@SubjectType", string.IsNullOrWhiteSpace(s.SubjectType) ? "Core" : s.SubjectType.Trim());
            dp.Add("@Status", string.IsNullOrWhiteSpace(s.Status) ? "Active" : s.Status.Trim());
            dp.Add("@IsDelete", s.IsDelete);
            dp.Add("@CreatedDate", s.CreatedDate == default ? DateTime.Now : s.CreatedDate);
            dp.Add("@CreatedBy", s.CreatedBy);
            dp.Add("@ModifiedDate", DateTime.Now);
            dp.Add("@ModifiedBy", s.ModifiedBy);
            dp.Add("@ReturnId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return InsertUpdateAsync("InsertUpdateSubject", dp, outputParamName: "@ReturnId", duplicateKeyReturnValue: -2);
        }

        public Subject? GetSubjectById(int? id)
            => GetSubjectByIdAsync(id).GetAwaiter().GetResult();

        public Task<Subject?> GetSubjectByIdAsync(int? id)
            => GetByIdAsync<SubjectDbRecord>("GetSubjectById", "@SubjectId", id);

        public int DeleteSubject(int? id)
            => DeleteSubjectAsync(id).GetAwaiter().GetResult();

        public Task<int> DeleteSubjectAsync(int? id)
            => DeleteAsync("DeleteSubject", "@SubjectId", id);

        public List<Subject> GetSubjectByName()
            => GetSubjectByNameAsync().GetAwaiter().GetResult();

        public Task<List<Subject>> GetSubjectByNameAsync()
            => SelectAllAsync<SubjectDbRecord>("GetSubjectByName");

        public List<Subject> GetSubjectNameByClassRoomId(int? id)
            => GetSubjectNameByClassRoomIdAsync(id).GetAwaiter().GetResult();

        public Task<List<Subject>> GetSubjectNameByClassRoomIdAsync(int? id)
            => SelectAllAsync<SubjectDbRecord>(
                "GetSubjectNameByClassRoomId",
                new { ClassRoomId = id });
    }
}
