using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface ITeacherRepository : IGenericRepository<Teacher>
    {
        PagedResult<Teacher> GetTeacherList(int pageNo, int pageSize);
        Task<PagedResult<Teacher>> GetTeacherListAsync(int pageNo, int pageSize);

        PagedResult<Teacher> GetTeacherList(int pageNo, int pageSize, string? searchTerm);
        Task<PagedResult<Teacher>> GetTeacherListAsync(int pageNo, int pageSize, string? searchTerm);

        int InsertUpdateTeacher(Teacher t);
        Task<int> InsertUpdateTeacherAsync(Teacher t);

        Teacher? GetTeacherById(int? id);
        Task<Teacher?> GetTeacherByIdAsync(int? id);

        int DeleteTeacher(int? id);
        Task<int> DeleteTeacherAsync(int? id);

        List<Teacher> GetTeachers();
        Task<List<Teacher>> GetTeachersAsync();

        List<Teacher> GetTeacherAttendence();
        Task<List<Teacher>> GetTeacherAttendenceAsync();
    }
}
