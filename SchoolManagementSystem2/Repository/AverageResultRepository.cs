using AutoMapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public class AverageResultRepository : GenericRepository<AverageResult>, IAverageResultRepository
    {
        public AverageResultRepository(DbContext context, IMapper? mapper = null)
            : base(context, mapper)
        {
        }

        public AverageResult GetAverageResult()
            => GetAverageResultAsync().GetAwaiter().GetResult();

        public async Task<AverageResult> GetAverageResultAsync()
        {
            var rows = await ExecuteSelectAllAsync<AverageResultRowRecord, AverageResultRowRecord>(
                "GetAverageResult",
                suppressErrors: true);

            return Mapper.Map<AverageResult>(rows);
        }
    }
}
