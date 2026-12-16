using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface ILoginRepository : IGenericRepository<Login>
    {
        int TeacherLogin(Login L);
        Task<int> TeacherLoginAsync(Login L);

        Teacher? GetTeacherByName(string? name);
        Task<Teacher?> GetTeacherByNameAsync(string? name);

        Student? GetStudentByEmail(string? email);
        Task<Student?> GetStudentByEmailAsync(string? email);

        Task<AdminUserDbRecord?> GetAdminByEmailAsync(string? email);

        Task<bool> UpdateTeacherPasswordAsync(int teacherId, string passwordHash);
        Task<bool> UpdateStudentPasswordAsync(int studentId, string passwordHash);
        Task<bool> UpdateAdminPasswordAsync(int userId, string passwordHash);
    }
}
