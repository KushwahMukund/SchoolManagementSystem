using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Models;
using System.Data;
using System.Data.SqlClient;

namespace SchoolManagementSystem2.Repository
{
    public class AttendenceRepository:IAttendenceRepository
    {
        private readonly DbContext dbContext;
        
        public AttendenceRepository(DbContext context)
        {
            dbContext = context;
        }

        public int InsertUpdateAttendence(Attendence attendence)
        {
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("InsertUpdateAttendence", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@STUDENTID", attendence.StudentId);
                cmd.Parameters.AddWithValue("@CLASSROOMID", attendence.ClassRoomId);
                cmd.Parameters.AddWithValue("@STATUS", attendence.Status);
                cmd.Parameters.AddWithValue("@TEACHERID", attendence.TeacherId);
                cmd.Parameters.AddWithValue("@UserId", attendence.CreatedBy);
                return cmd.ExecuteNonQuery();
            }

        }


      

    }
}
