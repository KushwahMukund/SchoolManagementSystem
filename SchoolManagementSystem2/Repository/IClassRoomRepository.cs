using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IClassRoomRepository
    {
        PagedResult<ClassRoom> GetClassroomList(int pageNo, int pageSize);
        int InsertUpdateClassRoom(ClassRoom Cr);
        int DeleteClassRoom(int? id);
        ClassRoom GetClassRoomById(int? id);
        List<ClassRoom> GetClassRoomName();
    }
}
