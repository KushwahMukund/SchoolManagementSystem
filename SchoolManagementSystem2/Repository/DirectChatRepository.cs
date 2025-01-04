
using DocumentFormat.OpenXml.Drawing.Charts;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Models;
using System.Data;
using System.Data.SqlClient;

namespace SchoolManagementSystem2.Repository
{
    public class DirectChatRepository:IDirectChatRepository
    {
        private readonly DbContext _dbContext;
        public DirectChatRepository(DbContext dbContext)
        {
            _dbContext = dbContext; 
        }



        public List<DirectChat> GetTeacherDirectChatById(int? id)
        {
            List<DirectChat> directChats = new List<DirectChat>();
            using (var connection = _dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("[GetTeacherDirectChatById]", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TeacherId", id);
                connection.Open();
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    
                    var directChat = new DirectChat();
                    {
                        directChat.TeacherName = Convert.ToString(dataReader["Name"]);
                        directChat.TeacherImage = Convert.ToString(dataReader["Image"]);
                        directChat.Message = Convert.ToString(dataReader["Message"]);
                        directChat.Date = (dataReader["Date"] == DBNull.Value) ? DateTime.Now : Convert.ToDateTime(dataReader["Date"]);
                        directChats.Add(directChat);
                    }
                }
                return directChats;
            }
        }


    }
}
