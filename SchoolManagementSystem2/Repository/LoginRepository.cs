//using NuGet.Protocol.Plugins;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Models;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;

namespace SchoolManagementSystem2.Repository
{
    public class LoginRepository:ILoginRepository
    {
        private readonly DbContext dbContext;
        public LoginRepository(DbContext context)
        {
            dbContext = context;
        }
        public int TeacherLogin(Login L)

        {
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("TeacherAndStudentLogin", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@UserId", L.Email);
                cmd.Parameters.AddWithValue("@Password", L.Password);
                cmd.Parameters.AddWithValue("@Role", L.Role);
                SqlParameter parameter = new SqlParameter();
                parameter.ParameterName = "@IsValid";
                parameter.SqlDbType = SqlDbType.Bit;
                parameter.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(parameter);
                
                cmd.ExecuteNonQuery();
                int res = Convert.ToInt32(parameter.Value);

                return res;
            }
        }

        public Teacher GetTeacherByName(String? email)
        {
            Teacher teacher = new Teacher();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetTeacherByName", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@UserName", email);
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    teacher.TeacherId = Convert.ToInt32(dataReader["TeacherId"]);
                    teacher.Email = Convert.ToString(dataReader["Email"]);
                    teacher.Password = Convert.ToString(dataReader["Password"]);
                    teacher.Name = Convert.ToString(dataReader["Name"]);
                    teacher.DateOfBirth = Convert.ToDateTime(dataReader["DateOfBirth"]);
                    teacher.Sex = Convert.ToString(dataReader["Sex"]);
                    teacher.Image = Convert.ToString(dataReader["Image"]);
                    teacher.Address = Convert.ToString(dataReader["Address"]);
                    teacher.Phone = Convert.ToString(dataReader["Phone"]);
                    teacher.ModifiedBy = Convert.ToInt32(dataReader["ModifiedBy"]);
                }
                return teacher;
            }

        }


        public Student GetStudentByEmail(String? email)
        {
            Student student = new Student();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetStudentByEmail", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@UserName", email);
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    student.StudentId = Convert.ToInt32(dataReader["StudentId"]);
                    student.Email = Convert.ToString(dataReader["Email"]);
                    student.Name = Convert.ToString(dataReader["Name"]);
                    student.Image = Convert.ToString(dataReader["Image"]);
                    
                }
                return student;
            }

        }

    }
}
