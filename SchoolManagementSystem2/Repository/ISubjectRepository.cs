using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface ISubjectRepository : IGenericRepository<Subject>
    {
        PagedResult<Subject> GetSubjectList(int pageNo, int PageSize);
        Task<PagedResult<Subject>> GetSubjectListAsync(int pageNo, int pageSize);

        PagedResult<Subject> GetSubjectList(int pageNo, int pageSize, string? searchTerm);
        Task<PagedResult<Subject>> GetSubjectListAsync(int pageNo, int pageSize, string? searchTerm);

        int InsertUpdateSubject(Subject s);
        Task<int> InsertUpdateSubjectAsync(Subject s);

        Subject? GetSubjectById(int? id);
        Task<Subject?> GetSubjectByIdAsync(int? id);

        int DeleteSubject(int? id);
        Task<int> DeleteSubjectAsync(int? id);

        List<Subject> GetSubjectByName();
        Task<List<Subject>> GetSubjectByNameAsync();

        List<Subject> GetSubjectNameByClassRoomId(int? id);
        Task<List<Subject>> GetSubjectNameByClassRoomIdAsync(int? id);
    }
}
