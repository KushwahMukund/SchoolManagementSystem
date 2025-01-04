using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Models;
using System.Data;
using System.Data.SqlClient;

namespace SchoolManagementSystem2.Repository
{
    public class TeacherAttendenceRespository:ITeacherAttendenceRepository
    {
       private readonly DbContext _dbcontext; 

        public TeacherAttendenceRespository(DbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public int InsertUpdateTeacherAttendence(TeacherAttendence teacherAttendence)
        {
            using (var connection = _dbcontext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("InsertUpdateTeacherAttendence", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@TEACHERID", teacherAttendence.TeacherId);
                cmd.Parameters.AddWithValue("@STATUS", teacherAttendence.Status);
                cmd.Parameters.AddWithValue("@UserId", teacherAttendence.CreatedBy);
                return cmd.ExecuteNonQuery();
            }

        }
        public List<TeacherAttendence> GetPresentTeachers()
        {
            List<TeacherAttendence> teachers = new List<TeacherAttendence>();
            using (var connection = _dbcontext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetPresentTeachers", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var teacher = new TeacherAttendence();
                    {
                        teacher.AttendenceId = Convert.ToInt32(dataReader["AttendenceId"]);
                        teacher.Status = Convert.ToBoolean(dataReader["Status"]);

                        teachers.Add(teacher);
                    }
                }
                return teachers;
            }
        }



        public List<TeacherAttendence> GetAbsentTeachers()
        {
            List<TeacherAttendence> teachers = new List<TeacherAttendence>();
            using (var connection = _dbcontext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetAbsentTeachers", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var teacher = new TeacherAttendence();
                    {
                        teacher.AttendenceId = Convert.ToInt32(dataReader["AttendenceId"]);
                        teacher.Status = Convert.ToBoolean(dataReader["Status"]);

                        teachers.Add(teacher);
                    }
                }
                return teachers;
            }
        }



    }
}
