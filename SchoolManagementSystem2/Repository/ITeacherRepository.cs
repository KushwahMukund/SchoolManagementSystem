
using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.SubjectRepository
{
    public interface ITeacherRepository
    {
        PagedResult<Teacher> GetTeacherList(int pageNo, int pageSize);
        int InsertUpdateTeacher(Teacher t);
        Teacher GetTeacherById(int? id);

        int DeleteTeacher(int? id);

        List<Teacher> GetTeachers();

        List<Teacher> GetTeacherAttendence();



    }
}
