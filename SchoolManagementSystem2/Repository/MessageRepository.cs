using AutoMapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public class MessageRepository : GenericRepository<Message>, IMessageRepository
    {
        public MessageRepository(DbContext dbContext, IMapper? mapper = null)
            : base(dbContext, mapper)
        {
        }
    }
}
