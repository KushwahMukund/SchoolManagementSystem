using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IAttendenceRepository : IGenericRepository<Attendence>
    {
        int InsertUpdateAttendence(Attendence A);
        Task<int> InsertUpdateAttendenceAsync(Attendence A);
    }
}
