using AutoMapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public class AttendenceRepository : GenericRepository<Attendence>, IAttendenceRepository
    {
        public AttendenceRepository(DbContext dbContext, IMapper? mapper = null)
            : base(dbContext, mapper)
        {
        }

        public int InsertUpdateAttendence(Attendence A)
            => InsertUpdateAttendenceAsync(A).GetAwaiter().GetResult();

        public Task<int> InsertUpdateAttendenceAsync(Attendence A)
            => InsertUpdateAsync("InsertUpdateAttendence", new
            {
                STUDENTID = A.StudentId,
                CLASSROOMID = A.ClassRoomId,
                STATUS = A.Status,
                TEACHERID = A.TeacherId,
                UserId = A.CreatedBy
            });
    }
}
