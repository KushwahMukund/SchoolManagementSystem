using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IDirectChatRepository : IGenericRepository<DirectChat>
    {
        List<DirectChat> GetTeacherDirectChatById(int? id);
        Task<List<DirectChat>> GetTeacherDirectChatByIdAsync(int? id);
    }
}
