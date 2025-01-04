using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface ITeacherAttendenceRepository
    {
        int InsertUpdateTeacherAttendence(TeacherAttendence teacherAttendence);

        List<TeacherAttendence> GetPresentTeachers();

        List<TeacherAttendence> GetAbsentTeachers();
    }
}
