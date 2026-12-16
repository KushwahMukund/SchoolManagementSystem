using AutoMapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public class RoleManagementRepository : GenericRepository<RoleDetail>, IRoleManagementRepository
    {
        public RoleManagementRepository(DbContext dbContext, IMapper? mapper = null)
            : base(dbContext, mapper)
        {
        }

        public int InsertUpdateRole(int RoleType, int UserId, int ScreenId, bool IsAdd, bool IsEdit, bool IsDelete)
            => InsertUpdateRoleAsync(RoleType, UserId, ScreenId, IsAdd, IsEdit, IsDelete).GetAwaiter().GetResult();

        public Task<int> InsertUpdateRoleAsync(int RoleType, int UserId, int ScreenId, bool IsAdd, bool IsEdit, bool IsDelete)
            => InsertUpdateAsync("InsertUpdateRole", new { RoleType, UserId, ScreenId, IsAdd, IsEdit, IsDelete });

        public RoleManagement GetRoleManagementListByRoleType(int? id)
            => GetRoleManagementListByRoleTypeAsync(id).GetAwaiter().GetResult();

        public async Task<RoleManagement> GetRoleManagementListByRoleTypeAsync(int? id)
        {
            var roleDetails = await SelectAllAsync("[GetRoleManagementListByRoleType]", new { RoleType = id });
            return new RoleManagement { RoleDetails = roleDetails };
        }

        public RoleManagement GetRoleManagementList()
            => GetRoleManagementListAsync().GetAwaiter().GetResult();

        public async Task<RoleManagement> GetRoleManagementListAsync()
        {
            var roleDetails = await SelectAllAsync("[GetRoleManagementList]");
            return new RoleManagement { RoleDetails = roleDetails };
        }
    }
}
