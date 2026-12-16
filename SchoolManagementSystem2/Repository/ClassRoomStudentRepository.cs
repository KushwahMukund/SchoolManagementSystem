using AutoMapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public class ClassRoomStudentRepository : GenericRepository<ClassRoomStudent>, IClassRoomStudentRepository
    {
        public ClassRoomStudentRepository(DbContext context, IMapper? mapper = null)
            : base(context, mapper)
        {
        }

        public PagedResult<ClassRoomStudent> GetClassRoomStudentList(int pageNo, int pageSize)
            => GetClassRoomStudentListAsync(pageNo, pageSize).GetAwaiter().GetResult();

        public PagedResult<ClassRoomStudent> GetClassRoomStudentList(int pageNo, int pageSize, string? searchTerm)
            => GetClassRoomStudentListAsync(pageNo, pageSize, searchTerm).GetAwaiter().GetResult();

        public Task<PagedResult<ClassRoomStudent>> GetClassRoomStudentListAsync(int pageNo, int pageSize, string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetClassRoomStudentListAsync(pageNo, pageSize);
            }

            const string countSql = @"
                SELECT COUNT(*)
                FROM tblClassRoomStudent crs
                INNER JOIN tblClassRoom cr ON crs.ClassRoomId = cr.ClassRoomId
                INNER JOIN tblStudent std ON crs.StudentId = std.StudentId
                WHERE ISNULL(crs.IsDelete, 0) = 0
                  AND (
                      std.Name LIKE @Search ESCAPE '\'
                      OR cr.Section LIKE @Search ESCAPE '\'
                      OR cr.Grade LIKE @Search ESCAPE '\'
                  );";

            const string dataSql = @"
                WITH FilteredClassRoomStudents AS (
                    SELECT
                        ROW_NUMBER() OVER (ORDER BY crs.ClassRoomStudentId DESC) AS RowNumber,
                        crs.ClassRoomStudentId,
                        std.Name,
                        cr.Section,
                        cr.Grade
                    FROM tblClassRoomStudent crs
                    INNER JOIN tblClassRoom cr ON crs.ClassRoomId = cr.ClassRoomId
                    INNER JOIN tblStudent std ON crs.StudentId = std.StudentId
                    WHERE ISNULL(crs.IsDelete, 0) = 0
                      AND (
                          std.Name LIKE @Search ESCAPE '\'
                          OR cr.Section LIKE @Search ESCAPE '\'
                          OR cr.Grade LIKE @Search ESCAPE '\'
                      )
                )
                SELECT ClassRoomStudentId, Name, Section, Grade
                FROM FilteredClassRoomStudents
                WHERE RowNumber BETWEEN ((@PageNumber - 1) * @RowsOfPage + 1) AND (@PageNumber * @RowsOfPage)
                ORDER BY RowNumber;";

            return SearchPagedAsync<ClassRoomStudentDbRecord>(countSql, dataSql, searchTerm, pageNo, pageSize, "ClassRoomStudent");
        }

        public Task<PagedResult<ClassRoomStudent>> GetClassRoomStudentListAsync(int pageNo, int pageSize)
            => GetPagedListAsync<ClassRoomStudentDbRecord>("GetClassRoomStudentList", pageNo, pageSize, "ClassRoomStudent");

        public int InsertUpdateClassRoomStudent(ClassRoomStudent Crs)
            => InsertUpdateClassRoomStudentAsync(Crs).GetAwaiter().GetResult();

        public Task<int> InsertUpdateClassRoomStudentAsync(ClassRoomStudent Crs)
            => InsertUpdateAsync("InsertUpdateClassRoomStudent", new
            {
                Crs.ClassRoomStudentId,
                StudentIds = Crs.StudentIds != null ? string.Join(",", Crs.StudentIds) : string.Empty,
                Crs.ClassRoomId,
                UserId = Crs.CreatedBy
            });

        public ClassRoomStudent? GetClassRoomStudentById(int? id)
            => GetClassRoomStudentByIdAsync(id).GetAwaiter().GetResult();

        public Task<ClassRoomStudent?> GetClassRoomStudentByIdAsync(int? id)
            => GetByIdAsync<ClassRoomStudentDbRecord>("GetClassRoomStudentById", "@ClassRoomStudentId", id);

        public int DeleteClassRoomStudent(int? id)
            => DeleteClassRoomStudentAsync(id).GetAwaiter().GetResult();

        public Task<int> DeleteClassRoomStudentAsync(int? id)
            => DeleteAsync("DeleteClassRoomStudent", "@ClassRoomStudentId", id);

        public List<Student> GetClassStudentNameAttendence(int? id)
            => GetClassStudentNameAttendenceAsync(id).GetAwaiter().GetResult();

        public Task<List<Student>> GetClassStudentNameAttendenceAsync(int? id)
            => ExecuteSelectAllAsync<StudentDbRecord, Student>(
                "GetClassStudentNameAttendence",
                new { ClassRoomId = id },
                suppressErrors: true);

        public List<Student> GetClassStudentNameForResult(int? id)
            => GetClassStudentNameForResultAsync(id).GetAwaiter().GetResult();

        public Task<List<Student>> GetClassStudentNameForResultAsync(int? id)
            => ExecuteSelectAllAsync<StudentDbRecord, Student>(
                "GetClassStudentNameForResult",
                new { ClassRoomId = id },
                suppressErrors: true);

        public List<ClassRoomStudent> GetClassRoomStudent()
            => GetClassRoomStudentAsync().GetAwaiter().GetResult();

        public Task<List<ClassRoomStudent>> GetClassRoomStudentAsync()
            => SelectAllAsync<ClassRoomStudentDbRecord>("GetClassRoomStudent", suppressErrors: true);
    }
}
