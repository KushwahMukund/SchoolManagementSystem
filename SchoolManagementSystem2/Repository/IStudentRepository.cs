using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        PagedResult<Student> GetStudentList(int pageNo, int pageSize, int isAllRecords);
        Task<PagedResult<Student>> GetStudentListAsync(int pageNo, int pageSize, int isAllRecords);

        PagedResult<Student> GetStudentList(int pageNo, int pageSize, int isAllRecords, string? searchTerm);
        Task<PagedResult<Student>> GetStudentListAsync(int pageNo, int pageSize, int isAllRecords, string? searchTerm);

        int InsertUpdateStudent(Student s);
        Task<int> InsertUpdateStudentAsync(Student s);

        Student? GetStudentById(int? id);
        Task<Student?> GetStudentByIdAsync(int? id);

        int DeleteStudent(int? id);
        Task<int> DeleteStudentAsync(int? id);

        List<Student> GetStudentName();
        Task<List<Student>> GetStudentNameAsync();

        List<Student> GetTotalNewStudent();
        Task<List<Student>> GetTotalNewStudentAsync();
    }
}
