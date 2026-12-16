using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IExamRepository : IGenericRepository<Exam>
    {
        PagedResult<Exam> GetExamDetail(int pageNo, int pageSize);
        Task<PagedResult<Exam>> GetExamDetailAsync(int pageNo, int pageSize);

        PagedResult<Exam> GetExamDetail(int pageNo, int pageSize, string? searchTerm);
        Task<PagedResult<Exam>> GetExamDetailAsync(int pageNo, int pageSize, string? searchTerm);

        Exam? GetExamById(int? id);
        Task<Exam?> GetExamByIdAsync(int? id);

        int InsertUpdateExam(Exam E);
        Task<int> InsertUpdateExamAsync(Exam E);

        int DeleteExam(int? id);
        Task<int> DeleteExamAsync(int? id);

        List<Exam> GetExamByType();
        Task<List<Exam>> GetExamByTypeAsync();
    }
}
