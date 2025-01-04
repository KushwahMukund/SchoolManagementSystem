using SchoolManagementSystem2.Controllers;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Extensions;
using SchoolManagementSystem2.Models;
using System.Data;
using System.Data.SqlClient;

namespace SchoolManagementSystem2.Repository
{
    public class SubjectRepository:ISubjectRepository
    {
        private readonly DbContext dbContext;
        public SubjectRepository(DbContext context)
        {
            dbContext = context;
        }

       
        public PagedResult<Subject> GetSubjectList(int pageNo, int PageSize)
        {
            List<Subject> subjects = new List<Subject>();   
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetSubjectList", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PageNumber", pageNo);
                cmd.Parameters.AddWithValue("@RowsOfPage", PageSize);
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
                    var subject = new Subject();
                    {
                        subject.SubjectId = Convert.ToInt32(ds.Tables[0].Rows[i]["SubjectId"]);
                        subject.Name = Convert.ToString(ds.Tables[0].Rows[i]["Name"]);
                        subject.Grade = Convert.ToInt32(ds.Tables[0].Rows[i]["Grade"]);
                        subject.Description = Convert.ToString(ds.Tables[0].Rows[i]["Description"]);
                          subjects.Add(subject);
                    }
                }
                int TotalRecords = int.Parse(cmd.Parameters["@TotalRecords"].Value.ToString());
                return subjects.GetPaged<Subject>(TotalRecords, pageNo, PageSize, "");
            }
            
        }

        public int InsertUpdateSubject(Subject s)
        {
            using(var connection= dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("InsertUpdateSubject", (SqlConnection)connection);
                cmd.CommandType=CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@SubjectId",s.SubjectId);
                cmd.Parameters.AddWithValue("@Name", s.Name);
                cmd.Parameters.AddWithValue("@Grade", s.Grade);
                cmd.Parameters.AddWithValue("@Description", s.Description);
                cmd.Parameters.AddWithValue("@IsDelete", s.IsDelete);
                cmd.Parameters.AddWithValue("@CreatedDate", s.CreatedDate);
                cmd.Parameters.AddWithValue("@CreatedBy", s.CreatedBy);
                cmd.Parameters.AddWithValue("@ModifiedDate", s.ModifiedDate);
                cmd.Parameters.AddWithValue("@ModifiedBy", s.ModifiedBy);
                SqlParameter outPutParameter = new SqlParameter();
                outPutParameter.ParameterName = "@ReturnId";
                outPutParameter.SqlDbType = System.Data.SqlDbType.Int;
                outPutParameter.Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters.Add(outPutParameter);

                
                cmd.ExecuteScalar();
               
                int test = int.Parse(cmd.Parameters["@ReturnId"].Value.ToString());

                return test;



            }
            
        }


        public Subject GetSubjectById(int? id)
        {
            Subject subject = new Subject();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetSubjectById", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@SubjectId", id);
                SqlDataReader dataReader = cmd.ExecuteReader();
                while(dataReader.Read())
                {
                    subject.SubjectId = Convert.ToInt32(dataReader["SubjectId"]);
                    subject.Name = Convert.ToString(dataReader["Name"]);
                    subject.Grade = Convert.ToInt32(dataReader["Grade"]);
                    subject.Description = Convert.ToString(dataReader["Description"]);
                    subject.ModifiedBy = Convert.ToInt32(dataReader["ModifiedBy"]);

                }
            }
                return (subject);
        }

        public int DeleteSubject(int? id)
        {
            using (var connection = dbContext.CreateConnection())
            {
                var cmd = new SqlCommand("DeleteSubject", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SubjectId", id);
                return cmd.ExecuteNonQuery();
            }
               
        }


        public List<Subject> GetSubjectByName()
        {
            List<Subject> subjects = new List<Subject>();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetSubjectByName", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var subject = new Subject();
                    {
                        subject.SubjectId = Convert.ToInt32(dataReader["SubjectId"]);
                        subject.Name = Convert.ToString(dataReader["Name"]);
                        subject.Grade = Convert.ToInt32(dataReader["Grade"]);
                        subject.Description = Convert.ToString(dataReader["Description"]);
                        subjects.Add(subject);
                    }
                }
                return subjects;
            }
        }

        public List<Subject> GetSubjectNameByClassRoomId(int? id)
        {
            List<Subject> subjects = new List<Subject>();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetSubjectNameByClassRoomId", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ClassRoomId", id);
                connection.Open();
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var subject = new Subject();
                    {
                        subject.SubjectId = Convert.ToInt32(dataReader["SubjectId"]);
                        subject.Name = Convert.ToString(dataReader["Name"]);
                        subjects.Add(subject);
                    }
                }
                return subjects;
            }
        }
    }
}
