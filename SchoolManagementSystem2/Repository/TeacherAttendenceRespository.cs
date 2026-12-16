using AutoMapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public class TeacherAttendanceRepository : GenericRepository<TeacherAttendence>, ITeacherAttendenceRepository
    {
        public TeacherAttendanceRepository(DbContext dbcontext, IMapper? mapper = null)
            : base(dbcontext, mapper)
        {
        }

        public int InsertUpdateTeacherAttendence(TeacherAttendence teacherAttendence)
            => InsertUpdateTeacherAttendenceAsync(teacherAttendence).GetAwaiter().GetResult();

        public Task<int> InsertUpdateTeacherAttendenceAsync(TeacherAttendence teacherAttendence)
        {
            ArgumentNullException.ThrowIfNull(teacherAttendence);

            return InsertUpdateAsync("InsertUpdateTeacherAttendence", new
            {
                TEACHERID = teacherAttendence.TeacherId,
                STATUS = teacherAttendence.Status,
                UserId = teacherAttendence.CreatedBy
            });
        }

        public List<TeacherAttendence> GetPresentTeachers()
            => GetPresentTeachersAsync().GetAwaiter().GetResult();

        public Task<List<TeacherAttendence>> GetPresentTeachersAsync()
            => SelectAllAsync("GetPresentTeachers", suppressErrors: true);

        public List<TeacherAttendence> GetAbsentTeachers()
            => GetAbsentTeachersAsync().GetAwaiter().GetResult();

        public Task<List<TeacherAttendence>> GetAbsentTeachersAsync()
            => SelectAllAsync("GetAbsentTeachers", suppressErrors: true);
    }

    // Retained for backward-compatibility with existing DI registrations
    public class TeacherAttendenceRespository : TeacherAttendanceRepository
    {
        public TeacherAttendenceRespository(DbContext dbcontext, IMapper? mapper = null)
            : base(dbcontext, mapper)
        {
        }
    }
}
