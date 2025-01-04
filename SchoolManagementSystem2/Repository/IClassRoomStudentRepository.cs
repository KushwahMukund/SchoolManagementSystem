using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IClassRoomStudentRepository
    {
        PagedResult<ClassRoomStudent> GetClassRoomStudentList(int pageNo, int pageSize);
        int InsertUpdateClassRoomStudent(ClassRoomStudent Crs);

        ClassRoomStudent GetClassRoomStudentById(int? id);

        int DeleteClassRoomStudent(int? id);
        List<Student> GetClassStudentNameAttendence(int? id);
        List<Student> GetClassStudentNameForResult(int? id);
        List<ClassRoomStudent> GetClassRoomStudent();



    }
}
