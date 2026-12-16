using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface ITimeTableRepository : IGenericRepository<TimeTable>
    {
        PagedResult<TimeTable> GetTimeTableList(int pageNo, int pageSize);
        Task<PagedResult<TimeTable>> GetTimeTableListAsync(int pageNo, int pageSize);

        PagedResult<TimeTable> GetTimeTableList(int pageNo, int pageSize, string? searchTerm);
        Task<PagedResult<TimeTable>> GetTimeTableListAsync(int pageNo, int pageSize, string? searchTerm);

        int InsertupdateTimeTable(TimeTable Tt);
        Task<int> InsertupdateTimeTableAsync(TimeTable Tt);

        TimeTable? GetTimeTableById(int? id);
        Task<TimeTable?> GetTimeTableByIdAsync(int? id);

        int DeleteTimeTableById(int? id);
        Task<int> DeleteTimeTableByIdAsync(int? id);

        List<TimeTable> GetTimeTable();
        Task<List<TimeTable>> GetTimeTableAsync();
    }
}
