using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IResultRepository : IGenericRepository<Result>
    {
        PagedResult<Result> GetResultList(int pageNo, int pageSize);
        Task<PagedResult<Result>> GetResultListAsync(int pageNo, int pageSize);

        PagedResult<Result> GetResultList(int pageNo, int pageSize, string? searchTerm);
        Task<PagedResult<Result>> GetResultListAsync(int pageNo, int pageSize, string? searchTerm);

        int InserUpdateResult(Result R);
        Task<int> InserUpdateResultAsync(Result R);

        Result? GetResultById(int? id);
        Task<Result?> GetResultByIdAsync(int? id);

        int DeleteResult(int? id);
        Task<int> DeleteResultAsync(int? id);

        List<Result> GetResult();
        Task<List<Result>> GetResultAsync();

        List<Result> GetTopperResult();
        Task<List<Result>> GetTopperResultAsync();

        List<Result> GetTopperResultById(int? id);
        Task<List<Result>> GetTopperResultByIdAsync(int? id);

        List<Result> GetOverallResultsByExamType(int examType);
        Task<List<Result>> GetOverallResultsByExamTypeAsync(int examType);

        List<Result> GetStudentResultDetailByExamType(int studentId, int? examType = null);
        Task<List<Result>> GetStudentResultDetailByExamTypeAsync(int studentId, int? examType = null);
    }
}
