using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IBroadCastRepository : IGenericRepository<BroadCast>
    {
        int InsertUpdateBroadCast(BroadCast Bc);
        Task<int> InsertUpdateBroadCastAsync(BroadCast Bc);

        List<BroadCast> GetBroadCastMessage();
        Task<List<BroadCast>> GetBroadCastMessageAsync();

        PagedResult<BroadCast> GetBroadCastList(int pageNo, int PageSize);
        Task<PagedResult<BroadCast>> GetBroadCastListAsync(int pageNo, int pageSize);

        PagedResult<BroadCast> GetBroadCastList(int pageNo, int pageSize, string? searchTerm);
        Task<PagedResult<BroadCast>> GetBroadCastListAsync(int pageNo, int pageSize, string? searchTerm);

        BroadCast? GetBroadById(int? id);
        Task<BroadCast?> GetBroadByIdAsync(int? id);

        int DeleteBroadCast(int? id);
        Task<int> DeleteBroadCastAsync(int? id);
    }
}
