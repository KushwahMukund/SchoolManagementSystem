using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IAverageResultRepository : IGenericRepository<AverageResult>
    {
        AverageResult GetAverageResult();
        Task<AverageResult> GetAverageResultAsync();
    }
}
