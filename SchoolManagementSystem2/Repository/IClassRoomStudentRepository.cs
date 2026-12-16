using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IClassRoomStudentRepository : IGenericRepository<ClassRoomStudent>
    {
        PagedResult<ClassRoomStudent> GetClassRoomStudentList(int pageNo, int pageSize);
        Task<PagedResult<ClassRoomStudent>> GetClassRoomStudentListAsync(int pageNo, int pageSize);

        PagedResult<ClassRoomStudent> GetClassRoomStudentList(int pageNo, int pageSize, string? searchTerm);
        Task<PagedResult<ClassRoomStudent>> GetClassRoomStudentListAsync(int pageNo, int pageSize, string? searchTerm);

        int InsertUpdateClassRoomStudent(ClassRoomStudent Crs);
        Task<int> InsertUpdateClassRoomStudentAsync(ClassRoomStudent Crs);

        ClassRoomStudent? GetClassRoomStudentById(int? id);
        Task<ClassRoomStudent?> GetClassRoomStudentByIdAsync(int? id);

        int DeleteClassRoomStudent(int? id);
        Task<int> DeleteClassRoomStudentAsync(int? id);

        List<Student> GetClassStudentNameAttendence(int? id);
        Task<List<Student>> GetClassStudentNameAttendenceAsync(int? id);

        List<Student> GetClassStudentNameForResult(int? id);
        Task<List<Student>> GetClassStudentNameForResultAsync(int? id);

        List<ClassRoomStudent> GetClassRoomStudent();
        Task<List<ClassRoomStudent>> GetClassRoomStudentAsync();
    }
}
