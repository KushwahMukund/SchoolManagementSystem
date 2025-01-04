using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IDirectChatRepository
    {
        List<DirectChat> GetTeacherDirectChatById(int? id);
    }
}
