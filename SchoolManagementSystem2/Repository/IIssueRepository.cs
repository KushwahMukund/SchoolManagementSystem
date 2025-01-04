using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IIssueRepository
    {
        int InsertUpdateIssue(Issue S);
        PagedResult<Issue> GetIssueList(int pageNo, int pageSize);
        Issue GetIssueById(int? id);
        int DeleteIssue(int? id);
        List<Issue> GetIssue();
    }
}
