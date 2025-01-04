using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IRoleManagementRepository
    {
        int InsertUpdateRole(int RoleType, int UserId, int ScreenId, bool IsAdd,
            bool IsEdit, bool IsDelete);
        RoleManagement GetRoleManagementListByRoleType(int? id);
        RoleManagement GetRoleManagementList();
    }
}
