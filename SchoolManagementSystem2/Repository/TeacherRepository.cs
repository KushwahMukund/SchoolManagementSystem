using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Models;
using System.Data.SqlClient;
using System.Data;
using SchoolManagementSystem2.Extensions;

namespace SchoolManagementSystem2.SubjectRepository
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly DbContext dbContext;
        public TeacherRepository(DbContext context)
        {
            dbContext = context;
        }

        public PagedResult<Teacher> GetTeacherList(int pageNo, int pageSize)
        {
            List<Teacher> teachers = new List<Teacher>();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetTeacherList", (SqlConnection)connection);
               
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PageNumber", pageNo);
                cmd.Parameters.AddWithValue("@RowsOfPage", pageSize);
                SqlParameter ReturnDuplicate = new SqlParameter();
                ReturnDuplicate.ParameterName = "@TotalRecords";
                ReturnDuplicate.SqlDbType = System.Data.SqlDbType.Int;
                ReturnDuplicate.Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters.Add(ReturnDuplicate);
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                connection.Open();
                DataSet ds= new DataSet();
                da.Fill(ds, "ds");
                connection.Close();

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    var teacher = new Teacher();
                    {
                        teacher.TeacherId = Convert.ToInt32(ds.Tables[0].Rows[i]["TeacherId"]);
                        teacher.Email = Convert.ToString(ds.Tables[0].Rows[i]["Email"]);
                        teacher.Name = Convert.ToString(ds.Tables[0].Rows[i]["Name"]);
                        teacher.DateOfBirth = Convert.ToDateTime(ds.Tables[0].Rows[i]["DateOfBirth"]);
                        teacher.Sex = Convert.ToString(ds.Tables[0].Rows[i]["Sex"]);
                        teacher.Phone = Convert.ToString(ds.Tables[0].Rows[i]["Phone"]);
                        teacher.Image = Convert.ToString(ds.Tables[0].Rows[i]["Image"]);
                        teacher.DateOfJoining = Convert.ToDateTime(ds.Tables[0].Rows[i]["DateOfJoining"]);
                        teachers.Add(teacher);
                    }
                }
                int TotalRecords = int.Parse(cmd.Parameters["@TotalRecords"].Value.ToString());
                return teachers.GetPaged<Teacher>(TotalRecords, pageNo, pageSize, "");
            }
            

        }

        public int InsertUpdateTeacher(Teacher t)
        {
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("InsertUpdateTeacher", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@TeacherId", t.TeacherId);
                cmd.Parameters.AddWithValue("@Email", t.Email);
                cmd.Parameters.AddWithValue("@Password", t.Password);
                cmd.Parameters.AddWithValue("@Name", t.Name);
                cmd.Parameters.AddWithValue("@DateOfBirth", t.DateOfBirth);
                cmd.Parameters.AddWithValue("@Sex", t.Sex);
                cmd.Parameters.AddWithValue("@Image", t.Image);
                cmd.Parameters.AddWithValue("@Address", t.Address);
                cmd.Parameters.AddWithValue("@Phone", t.Phone);
                cmd.Parameters.AddWithValue("@DateOfJoining", t.DateOfJoining);
                cmd.Parameters.AddWithValue("@UserId", t.CreatedBy);
                SqlParameter outPutParameter = new SqlParameter();
                outPutParameter.ParameterName = "@ReturnId";
                outPutParameter.SqlDbType = System.Data.SqlDbType.Int;
                outPutParameter.Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters.Add(outPutParameter);
                SqlParameter ReturnDuplicate=new SqlParameter();
                ReturnDuplicate.ParameterName = "@ReturnDuplicate";
                ReturnDuplicate.SqlDbType = System.Data.SqlDbType.Int;
                ReturnDuplicate.Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters.Add(ReturnDuplicate);
                cmd.ExecuteScalar();
                
                int test = int.Parse(cmd.Parameters["@ReturnDuplicate"].Value.ToString());

                return test;



            }

        }

        public Teacher GetTeacherById(int? id)
        {
            Teacher teacher = new Teacher();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetTeacherById", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@TeacherId", id);
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    teacher.TeacherId = Convert.ToInt32(dataReader["TeacherId"]);
                    teacher.Email = Convert.ToString(dataReader["Email"]);
                    teacher.Password = Convert.ToString(dataReader["Password"]);
                    teacher.Name = Convert.ToString(dataReader["Name"]);
                    teacher.DateOfBirth = Convert.ToDateTime(dataReader["DateOfBirth"]);
                    teacher.Sex = Convert.ToString(dataReader["Sex"]);
                    teacher.Address = Convert.ToString(dataReader["Address"]);
                    teacher.Phone = Convert.ToString(dataReader["Phone"]);
                    teacher.Image = Convert.ToString(dataReader["Image"]);
                    teacher.ModifiedBy = Convert.ToInt32(dataReader["ModifiedBy"]);
                }
                return teacher;         
            }
        }

        public int DeleteTeacher(int? id)
        {
            using (var connection = dbContext.CreateConnection())
            {
                var cmd = new SqlCommand("DeleteTeacher", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TeacherId", id);
                return cmd.ExecuteNonQuery();
            }

        }

       

        public List<Teacher> GetTeachers()
        {
            List<Teacher> teacher = new List<Teacher>();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetTeachers", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var teachers = new Teacher();
                    {
                        teachers.TeacherId = Convert.ToInt32(dataReader["TeacherId"]);
                        teachers.Name = Convert.ToString(dataReader["Name"]);
                        teachers.Email = Convert.ToString(dataReader["Email"]);
                        teachers.DateOfJoining = Convert.ToDateTime(dataReader["DateOfJoining"]);
                        teachers.Phone = Convert.ToString(dataReader["Phone"]);
                        teachers.Image = Convert.ToString(dataReader["Image"]);
                        teachers.DateOfBirth = Convert.ToDateTime(dataReader["DateOfBirth"]);
                        teacher.Add(teachers);
                    }
                }
                return teacher;
            }
        }



        public List<Teacher> GetTeacherAttendence()
        {
            List<Teacher> teachers = new List<Teacher>();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetTeacherAttendence", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                
                connection.Open();

                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var teacher = new Teacher();
                    {
                        teacher.TeacherId = Convert.ToInt32(dataReader["TeacherId"]);
                        teacher.Name = Convert.ToString(dataReader["Name"]);
                        teacher.Status = Convert.ToBoolean(dataReader["Status"]);
                        teachers.Add(teacher);
                    }
                }
                return teachers;
            }
        }


    }
}
