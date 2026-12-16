using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IClassRoomRepository : IGenericRepository<ClassRoom>
    {
        PagedResult<ClassRoom> GetClassroomList(int pageNo, int pageSize);
        Task<PagedResult<ClassRoom>> GetClassroomListAsync(int pageNo, int pageSize);

        PagedResult<ClassRoom> GetClassroomList(int pageNo, int pageSize, string? searchTerm);
        Task<PagedResult<ClassRoom>> GetClassroomListAsync(int pageNo, int pageSize, string? searchTerm);

        int InsertUpdateClassRoom(ClassRoom Cr);
        Task<int> InsertUpdateClassRoomAsync(ClassRoom Cr);

        int DeleteClassRoom(int? id);
        Task<int> DeleteClassRoomAsync(int? id);

        ClassRoom? GetClassRoomById(int? id);
        Task<ClassRoom?> GetClassRoomByIdAsync(int? id);

        List<ClassRoom> GetClassRoomName();
        Task<List<ClassRoom>> GetClassRoomNameAsync();
    }
}
