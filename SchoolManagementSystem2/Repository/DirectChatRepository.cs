using AutoMapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public class DirectChatRepository : GenericRepository<DirectChat>, IDirectChatRepository
    {
        public DirectChatRepository(DbContext dbContext, IMapper? mapper = null)
            : base(dbContext, mapper)
        {
        }

        public List<DirectChat> GetTeacherDirectChatById(int? id)
            => GetTeacherDirectChatByIdAsync(id).GetAwaiter().GetResult();

        public Task<List<DirectChat>> GetTeacherDirectChatByIdAsync(int? id)
            => SelectAllAsync<DirectChatDbRecord>(
                "[GetTeacherDirectChatById]",
                new { TeacherId = id });
    }
}
