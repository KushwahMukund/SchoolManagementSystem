using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Models;
using System.Data.SqlClient;
using System.Data;
using System.Runtime.CompilerServices;
using SchoolManagementSystem2.Extensions;

namespace SchoolManagementSystem2.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly DbContext dbContext;
        public StudentRepository(DbContext Context)
        {
            dbContext = Context;
        }

        public PagedResult<Student> GetStudentList(int pageNo, int pageSize, int isAllRecords)
        {
            List<Student> students = new List<Student>();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetStudentList", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PageNumber", pageNo);
                cmd.Parameters.AddWithValue("@RowsOfPage", pageSize);
                cmd.Parameters.AddWithValue("@IsAllRecords", isAllRecords);
                SqlParameter Total = new SqlParameter();
                Total.ParameterName = "@TotalRecords";
                Total.SqlDbType = System.Data.SqlDbType.Int;
                Total.Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters.Add(Total);
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                connection.Open();
                DataSet ds = new DataSet();
                da.Fill(ds, "ds");
                connection.Close();
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    var student = new Student();
                    {
                        student.StudentId = Convert.ToInt32(ds.Tables[0].Rows[i]["StudentId"]);
                        student.Email = Convert.ToString(ds.Tables[0].Rows[i]["Email"]);

                        student.Name = Convert.ToString(ds.Tables[0].Rows[i]["Name"]);
                        student.ParentName = Convert.ToString(ds.Tables[0].Rows[i]["ParentName"]);

                        student.DateOfBirth = Convert.ToDateTime(ds.Tables[0].Rows[i]["DateOfBirth"]);
                        student.Sex = Convert.ToString(ds.Tables[0].Rows[i]["Sex"]);

                        student.Phone = Convert.ToString(ds.Tables[0].Rows[i]["Phone"]);
                        student.DateOfJoining = Convert.ToDateTime(ds.Tables[0].Rows[i]["DateOfJoining"]);

                        students.Add(student);
                    }
                }
                int TotalRecords = int.Parse(cmd.Parameters["@TotalRecords"].Value.ToString());
                return students.GetPaged<Student>(TotalRecords, pageNo, pageSize, "");
            }


        }

        public int InsertUpdateStudent(Student s)
        {
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("InsertUpdateStudent", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@StudentId", s.StudentId);
                cmd.Parameters.AddWithValue("@Email", s.Email);
                cmd.Parameters.AddWithValue("@Password", s.Password);
                cmd.Parameters.AddWithValue("@Name", s.Name);
                cmd.Parameters.AddWithValue("@ParentName", s.ParentName);
                cmd.Parameters.AddWithValue("@DateOfBirth", s.DateOfBirth);
                cmd.Parameters.AddWithValue("@Sex", s.Sex);
                cmd.Parameters.AddWithValue("@IMAGE", s.Image);
                cmd.Parameters.AddWithValue("@Address", s.Address);
                cmd.Parameters.AddWithValue("@Phone", s.Phone);
                cmd.Parameters.AddWithValue("@DateOfJoining", s.DateOfJoining);
                cmd.Parameters.AddWithValue("@UserId", s.CreatedBy);
                SqlParameter outPutParameter = new SqlParameter();
                outPutParameter.ParameterName = "@ReturnId";
                outPutParameter.SqlDbType = System.Data.SqlDbType.Int;
                outPutParameter.Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters.Add(outPutParameter);
                SqlParameter ReturnDuplicate = new SqlParameter();
                ReturnDuplicate.ParameterName = "@ReturnDuplicate";
                ReturnDuplicate.SqlDbType = System.Data.SqlDbType.Int;
                ReturnDuplicate.Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters.Add(ReturnDuplicate);
                cmd.ExecuteScalar();

                int test = int.Parse(cmd.Parameters["@ReturnDuplicate"].Value.ToString());

                return test;



            }

        }

        public Student GetStudentById(int? id)
        {
            Student student = new Student();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetStudentById", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@StudentId", id);
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    student.StudentId = Convert.ToInt32(dataReader["StudentId"]);
                    student.Email = Convert.ToString(dataReader["Email"]);
                    student.Password = Convert.ToString(dataReader["Password"]);
                    student.Name = Convert.ToString(dataReader["Name"]);
                    student.ParentName = Convert.ToString(dataReader["ParentName"]);
                    student.DateOfBirth = Convert.ToDateTime(dataReader["DateOfBirth"]);
                    student.Sex = Convert.ToString(dataReader["Sex"]);
                    student.Address = Convert.ToString(dataReader["Address"]);
                    student.Phone = Convert.ToString(dataReader["Phone"]);
                    student.ModifiedBy = Convert.ToInt32(dataReader["ModifiedBy"]);
                }
                return student;
            }
        }

        public int DeleteStudent(int? id)
        {
            using (var connection = dbContext.CreateConnection())
            {
                var cmd = new SqlCommand("DeleteStudent", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StudentId", id);
                return cmd.ExecuteNonQuery();
            }

        }

        public List<Student> GetStudentName()
        {
            List<Student> students = new List<Student>();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetStudentName", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var student = new Student();
                    {
                        student.StudentId = Convert.ToInt32(dataReader["StudentId"]);
                        student.Email = Convert.ToString(dataReader["Email"]);
                        student.Name = Convert.ToString(dataReader["Name"]);
                        student.ParentName = Convert.ToString(dataReader["ParentName"]);
                        student.DateOfBirth = Convert.ToDateTime(dataReader["DateOfBirth"]);
                        student.Sex = Convert.ToString(dataReader["Sex"]);
                        student.Address = Convert.ToString(dataReader["Address"]);
                        student.Phone = Convert.ToString(dataReader["Phone"]);
                        student.Image = Convert.ToString(dataReader["Image"]);
                        students.Add(student);
                    }
                }
                return students;
            }
        }



        public List<Student> GetTotalNewStudent()
        {
            List<Student> students = new List<Student>();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetTotalNewStudent", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var student = new Student();
                    {
                        student.StudentId = Convert.ToInt32(dataReader["StudentId"]);

                        students.Add(student);
                    }
                }
                return students;
            }
        }




    }
}
