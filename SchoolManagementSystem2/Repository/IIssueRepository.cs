using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IIssueRepository : IGenericRepository<Issue>
    {
        int InsertUpdateIssue(Issue S);
        Task<int> InsertUpdateIssueAsync(Issue S);

        PagedResult<Issue> GetIssueList(int pageNo, int pageSize);
        Task<PagedResult<Issue>> GetIssueListAsync(int pageNo, int pageSize);

        PagedResult<Issue> GetIssueList(int pageNo, int pageSize, string? searchTerm);
        Task<PagedResult<Issue>> GetIssueListAsync(int pageNo, int pageSize, string? searchTerm);

        Issue? GetIssueById(int? id);
        Task<Issue?> GetIssueByIdAsync(int? id);

        int DeleteIssue(int? id);
        Task<int> DeleteIssueAsync(int? id);

        List<Issue> GetIssue();
        Task<List<Issue>> GetIssueAsync();
    }
}
