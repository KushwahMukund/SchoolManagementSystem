using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface ITeacherAttendenceRepository : IGenericRepository<TeacherAttendence>
    {
        int InsertUpdateTeacherAttendence(TeacherAttendence teacherAttendence);
        Task<int> InsertUpdateTeacherAttendenceAsync(TeacherAttendence teacherAttendence);

        List<TeacherAttendence> GetPresentTeachers();
        Task<List<TeacherAttendence>> GetPresentTeachersAsync();

        List<TeacherAttendence> GetAbsentTeachers();
        Task<List<TeacherAttendence>> GetAbsentTeachersAsync();
    }
}
