using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Extensions;
using SchoolManagementSystem2.Models;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;

namespace SchoolManagementSystem2.Repository
{
    public class ClassRoomStudentRepository : IClassRoomStudentRepository
    {
        private readonly DbContext dbContext;
        public ClassRoomStudentRepository(DbContext context)
        {
            dbContext = context;
        }

        public PagedResult<ClassRoomStudent> GetClassRoomStudentList(int pageNo, int pageSize)
        {
            List<ClassRoomStudent> classRoomStudent = new List<ClassRoomStudent>();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetClassRoomStudentList", (SqlConnection)connection);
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
                DataSet ds = new DataSet();
                da.Fill(ds, "ds");
                connection.Close();

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    var classRoomStudents = new ClassRoomStudent();
                    {
                        classRoomStudents.ClassRoomStudentId = Convert.ToInt32(ds.Tables[0].Rows[i]["ClassRoomStudentId"]);

                        classRoomStudents.Name = Convert.ToString(ds.Tables[0].Rows[i]["Name"]);
                        classRoomStudents.Section = Convert.ToString(ds.Tables[0].Rows[i]["Section"]);
                        classRoomStudents.Grade = Convert.ToString(ds.Tables[0].Rows[i]["Grade"]);
                        classRoomStudent.Add(classRoomStudents);
                    }
                }
                int TotalRecords = int.Parse(cmd.Parameters["@TotalRecords"].Value.ToString());
                return classRoomStudent.GetPaged<ClassRoomStudent>(TotalRecords, pageNo, pageSize, "");

            }

        }

        public int InsertUpdateClassRoomStudent(ClassRoomStudent Crs)
        {
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("InsertUpdateClassRoomStudent", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@ClassRoomStudentId", Crs.ClassRoomStudentId);
                cmd.Parameters.AddWithValue("@StudentIds", string.Join(",", Crs.StudentIds));
                cmd.Parameters.AddWithValue("@ClassRoomId", Crs.ClassRoomId);
                cmd.Parameters.AddWithValue("@UserId", Crs.CreatedBy);
         
                return cmd.ExecuteNonQuery();
            }

        }

        public ClassRoomStudent GetClassRoomStudentById(int? id)
        {
            ClassRoomStudent classRoomStudent = new ClassRoomStudent();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetClassRoomStudentById", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@ClassRoomStudentId", id);
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    classRoomStudent.ClassRoomStudentId = Convert.ToInt32(dataReader["ClassRoomStudentId"]);
                    List<string> studentList = new List<string>();
                    studentList.Add(Convert.ToString(dataReader["StudentId"]));
                    classRoomStudent.StudentIds = studentList;
                    classRoomStudent.ClassRoomId = Convert.ToInt32(dataReader["ClassRoomId"]);
                    classRoomStudent.ModifiedBy = Convert.ToInt32(dataReader["ModifiedBy"]);
                }
                return classRoomStudent;
            }
        }

        public int DeleteClassRoomStudent(int? id)
        {
            using (var connection = dbContext.CreateConnection())
            {
                var cmd = new SqlCommand("DeleteClassRoomStudent", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ClassRoomStudentId", id);
                return cmd.ExecuteNonQuery();
            }

        }

        public List<Student> GetClassStudentNameAttendence(int? id)
        {
            List<Student> students = new List<Student>();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("[GetClassStudentNameAttendence]", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ClassRoomId",id);
                connection.Open();
            
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var student = new Student();
                    {
                        student.StudentId = Convert.ToInt32(dataReader["StudentId"]);
                        student.Name = Convert.ToString(dataReader["Name"]);
                        student.Status = Convert.ToBoolean(dataReader["Status"]);
                        students.Add(student);
                    }
                }
                return students;
            }
        }

        public List<Student> GetClassStudentNameForResult(int? id)
        {
            List<Student> students = new List<Student>();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetClassStudentNameForResult", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ClassRoomId", id);
                connection.Open();

                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var student = new Student();
                    {
                        student.StudentId = Convert.ToInt32(dataReader["StudentId"]);
                        student.Name = Convert.ToString(dataReader["Name"]);
                        students.Add(student);
                    }
                }
                return students;
            }
        }

        public List<ClassRoomStudent> GetClassRoomStudent()
        {
            List<ClassRoomStudent> classRoomStudents = new List<ClassRoomStudent>(); 
            using(var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetClassRoomStudent", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader dataReader=cmd.ExecuteReader();   
                while(dataReader.Read())
                {
                    var classRoomStudent = new ClassRoomStudent();
                    {
                        classRoomStudent.ClassRoomStudentId = Convert.ToInt32(dataReader["ClassRoomStudentId"]);
                        classRoomStudent.Section = Convert.ToString(dataReader["Section"]);
                        classRoomStudent.Grade = Convert.ToString(dataReader["Grade"]);
                        classRoomStudent.Name = Convert.ToString(dataReader["StudentName"]);
                        classRoomStudents.Add(classRoomStudent);
                    }
                }
                return classRoomStudents;
            }
        }

    }
}
