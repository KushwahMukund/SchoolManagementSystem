using Microsoft.EntityFrameworkCore;

namespace SchoolManagementSystem2.Repository
{
    public class MessageRepository:IMessageRepository
    {
        private readonly DbContext _dbContext;
        public MessageRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }       
    }
}
