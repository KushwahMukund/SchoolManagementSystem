using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IResultRepository
    {
        PagedResult<Result> GetResultList(int pageNo, int pageSize);
        int InserUpdateResult(Result R);
        Result GetResultById(int? id);
        int DeleteResult(int? id);
        List<Result> GetResult();
        List<Result> GetTopperResult();

      
        List<Result> GetTopperResultById(int? id);
    }
}
