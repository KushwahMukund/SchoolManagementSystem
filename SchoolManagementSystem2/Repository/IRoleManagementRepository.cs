using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IRoleManagementRepository : IGenericRepository<RoleDetail>
    {
        int InsertUpdateRole(int RoleType, int UserId, int ScreenId, bool IsAdd, bool IsEdit, bool IsDelete);
        Task<int> InsertUpdateRoleAsync(int RoleType, int UserId, int ScreenId, bool IsAdd, bool IsEdit, bool IsDelete);

        RoleManagement GetRoleManagementListByRoleType(int? id);
        Task<RoleManagement> GetRoleManagementListByRoleTypeAsync(int? id);

        RoleManagement GetRoleManagementList();
        Task<RoleManagement> GetRoleManagementListAsync();
    }
}
