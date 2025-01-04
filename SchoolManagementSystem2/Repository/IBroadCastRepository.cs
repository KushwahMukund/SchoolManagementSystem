using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IBroadCastRepository
    {
        int InsertUpdateBroadCast(BroadCast Bc);
        List<BroadCast> GetBroadCastMessage();
        PagedResult<BroadCast> GetBroadCastList(int pageNo, int PageSize);
        BroadCast GetBroadById(int? id);
        int DeleteBroadCast(int? id);
    }
}
