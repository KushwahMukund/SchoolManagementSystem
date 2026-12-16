using AutoMapper;
using Dapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;
using System.Data;

namespace SchoolManagementSystem2.Repository
{
    public class ClassRoomRepository : GenericRepository<ClassRoom>, IClassRoomRepository
    {
        public ClassRoomRepository(DbContext context, IMapper? mapper = null)
            : base(context, mapper)
        {
        }

        public PagedResult<ClassRoom> GetClassroomList(int pageNo, int pageSize)
            => GetClassroomListAsync(pageNo, pageSize).GetAwaiter().GetResult();

        public PagedResult<ClassRoom> GetClassroomList(int pageNo, int pageSize, string? searchTerm)
            => GetClassroomListAsync(pageNo, pageSize, searchTerm).GetAwaiter().GetResult();

        public Task<PagedResult<ClassRoom>> GetClassroomListAsync(int pageNo, int pageSize, string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetClassroomListAsync(pageNo, pageSize);
            }

            const string countSql = @"
                SELECT COUNT(*)
                FROM tblClassRoom cr
                INNER JOIN tblTeacher t ON cr.TeacherId = t.TeacherId
                WHERE ISNULL(cr.IsDelete, 0) = 0
                  AND (
                      cr.Section LIKE @Search ESCAPE '\'
                      OR cr.Grade LIKE @Search ESCAPE '\'
                      OR t.Name LIKE @Search ESCAPE '\'
                  );";

            const string dataSql = @"
                WITH FilteredClassRooms AS (
                    SELECT
                        ROW_NUMBER() OVER (ORDER BY cr.ClassRoomId DESC) AS RowNumber,
                        cr.ClassRoomId,
                        cr.Section,
                        cr.Grade,
                        t.Name
                    FROM tblClassRoom cr
                    INNER JOIN tblTeacher t ON cr.TeacherId = t.TeacherId
                    WHERE ISNULL(cr.IsDelete, 0) = 0
                      AND (
                          cr.Section LIKE @Search ESCAPE '\'
                          OR cr.Grade LIKE @Search ESCAPE '\'
                          OR t.Name LIKE @Search ESCAPE '\'
                      )
                )
                SELECT ClassRoomId, Section, Grade, Name
                FROM FilteredClassRooms
                WHERE RowNumber BETWEEN ((@PageNumber - 1) * @RowsOfPage + 1) AND (@PageNumber * @RowsOfPage)
                ORDER BY RowNumber;";

            return SearchPagedAsync<ClassRoomDbRecord>(countSql, dataSql, searchTerm, pageNo, pageSize, "ClassRoom");
        }

        public Task<PagedResult<ClassRoom>> GetClassroomListAsync(int pageNo, int pageSize)
            => GetPagedListAsync<ClassRoomDbRecord>("GetClassroomList", pageNo, pageSize, "ClassRoom");

        public int InsertUpdateClassRoom(ClassRoom Cr)
            => InsertUpdateClassRoomAsync(Cr).GetAwaiter().GetResult();

        public Task<int> InsertUpdateClassRoomAsync(ClassRoom Cr)
        {
            var dp = new DynamicParameters();
            dp.Add("@ClassRoomId", Cr.ClassRoomId);
            dp.Add("@Section", Cr.Section);
            dp.Add("@Grade", Cr.Grade);
            dp.Add("@TeacherId", Cr.TeacherId);
            dp.Add("@UserId", Cr.CreatedBy);
            dp.Add("@ReturnId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return InsertUpdateAsync("InsertUpdateClassRoom", dp, outputParamName: "@ReturnId");
        }

        public int DeleteClassRoom(int? id)
            => DeleteClassRoomAsync(id).GetAwaiter().GetResult();

        public Task<int> DeleteClassRoomAsync(int? id)
            => DeleteAsync("DeleteClassRoom", "@ClassRoomId", id);

        public ClassRoom? GetClassRoomById(int? id)
            => GetClassRoomByIdAsync(id).GetAwaiter().GetResult();

        public Task<ClassRoom?> GetClassRoomByIdAsync(int? id)
            => GetByIdAsync<ClassRoomDbRecord>("GetClassRoomById", "@ClassRoomId", id);

        public List<ClassRoom> GetClassRoomName()
            => GetClassRoomNameAsync().GetAwaiter().GetResult();

        public Task<List<ClassRoom>> GetClassRoomNameAsync()
            => SelectAllAsync<ClassRoomDbRecord>("GetClassRoomName", suppressErrors: true);
    }
}
