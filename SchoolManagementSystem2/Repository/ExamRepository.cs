using Microsoft.AspNetCore.Mvc.RazorPages;
//using NuGet.DependencyResolver;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Extensions;
using SchoolManagementSystem2.Models;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;

namespace SchoolManagementSystem2.Repository
{
    public class ExamRepository : IExamRepository
    {
        private readonly DbContext _context;
        public ExamRepository(DbContext context)
        {
            _context = context;
        }

        public PagedResult<Exam> GetExamDetail(int pageNo, int pageSize)
        {
            List<Exam> examList = new List<Exam>();
            using (var connection = _context.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetExamList", (SqlConnection)connection);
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
                    var exam = new Exam();
                    {
                        exam.ExamId = Convert.ToInt32(ds.Tables[0].Rows[i]["ExamId"]);
                        exam.Name = Convert.ToString(ds.Tables[0].Rows[i]["Name"]);
                        exam.Date = Convert.ToDateTime(ds.Tables[0].Rows[i]["Date"]);
                        exam.Type = Convert.ToInt32(ds.Tables[0].Rows[i]["Type"]);
                        examList.Add(exam);
                    }
                }
                int TotalRecords = int.Parse(cmd.Parameters["@TotalRecords"].Value.ToString());
                return examList.GetPaged<Exam>(TotalRecords, pageNo, pageSize, "");

            }
        }

        public Exam GetExamById(int? id)
        {
            Exam exam = new Exam();
            using (var connection = _context.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetExamById", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@ExamId", id);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    exam.ExamId = Convert.ToInt32(reader["ExamId"]);
                    exam.Date = Convert.ToDateTime(reader["Date"]);
                    exam.Name = Convert.ToString(reader["Name"]);
                    exam.Type = Convert.ToInt32(reader["Type"]);
                    exam.ModifiedBy = Convert.ToInt32(reader["ModifiedBy"]);

                }
            }
            return exam;
        }

        public int InsertUpdateExam(Exam E)
        {
            using (var connection = _context.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("InsertUpdateExam", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@ExamId", E.ExamId);
                cmd.Parameters.AddWithValue("@Date", E.Date);
                cmd.Parameters.AddWithValue("@Name", E.Name);
                cmd.Parameters.AddWithValue("@Type", E.Type);
                cmd.Parameters.AddWithValue("@UserId", E.ModifiedBy);
                SqlParameter outputparamer = new SqlParameter();
                outputparamer.ParameterName = "@ReturnId";
                outputparamer.SqlDbType = System.Data.SqlDbType.Int;
                outputparamer.Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters.Add(outputparamer);
                cmd.ExecuteScalar();

                int test = int.Parse(cmd.Parameters["@ReturnId"].Value.ToString());

                return test;
            }

        }

        public int DeleteExam(int? id)
        {
            using (var connection = _context.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("DeleteExam", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@ExamId", id);
                return cmd.ExecuteNonQuery();

            }

        }

        public List<Exam> GetExamByType()
        {
            List<Exam> exams = new List<Exam>();
            using (var connection = _context.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetExamByType", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var exam = new Exam();
                    {
                        exam.ExamId = Convert.ToInt32(dataReader["ExamId"]);
                        exam.Name = Convert.ToString(dataReader["Name"]);
                        exam.Type = Convert.ToInt32(dataReader["Type"]);
                        exams.Add(exam);
                    }
                }
                return exams;
            }
        }
    }
}

