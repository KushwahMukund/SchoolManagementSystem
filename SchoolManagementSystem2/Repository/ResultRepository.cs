using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Extensions;
using SchoolManagementSystem2.Models;
using System.Data;
using System.Data.SqlClient;

namespace SchoolManagementSystem2.Repository
{
    public class ResultRepository:IResultRepository
    {
        private readonly DbContext _context;    
        public ResultRepository(DbContext context)
        {
            _context = context;
        }

        public PagedResult<Result> GetResultList(int pageNo, int pageSize)
        {
            List<Result> results = new List<Result>();
            using (var connection = _context.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetResultList", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PageNumber", pageNo);
                cmd.Parameters.AddWithValue("@RowsOfPage", pageSize);
                SqlParameter TotalRecords = new SqlParameter();
                TotalRecords.ParameterName = "@TotalRecords";
                TotalRecords.SqlDbType = System.Data.SqlDbType.Int;
                TotalRecords.Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters.Add(TotalRecords);
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                connection.Open();
                DataSet ds = new DataSet();
                da.Fill(ds, "ds");
                connection.Close();

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    var result = new Result();
                    {
                        result.ResultId = Convert.ToInt32(ds.Tables[0].Rows[i]["ResultId"]);
                        result.StudentName = Convert.ToString(ds.Tables[0].Rows[i]["StudentName"]);
                        result.SubjcetName = Convert.ToString(ds.Tables[0].Rows[i]["SubjectName"]);
                        result.Type = Convert.ToInt32(ds.Tables[0].Rows[i]["Type"]);
                        result.Marks = Convert.ToInt32(ds.Tables[0].Rows[i]["Marks"]);
                        results.Add(result);
                    }
                }
                int TotalRecord = int.Parse(cmd.Parameters["@TotalRecords"].Value.ToString());
                return results.GetPaged<Result>(TotalRecord, pageNo, pageSize, "");

            }

        }


        public int InserUpdateResult(Result R)
        {
            using (var connection = _context.CreateConnection())
            {
                
                SqlCommand cmd = new SqlCommand("InsertUpdateResult", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                
                cmd.Parameters.AddWithValue("@ClassRoomId", R.ClassRoomId);
                cmd.Parameters.AddWithValue("@StudentId",R.StudentId);
                cmd.Parameters.AddWithValue("@SubjectId", R.SubjectId);
                cmd.Parameters.AddWithValue("@Marks", R.Marks);
                cmd.Parameters.AddWithValue("@ExamId",R.ExamId);
                cmd.Parameters.AddWithValue("@UserId", R.CreatedBy);
                return cmd.ExecuteNonQuery();
            }

        }


        public Result GetResultById(int? id)
        {
            Result result = new Result();
            using (var connection = _context.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetResultById", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@ResultId", id);
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    result.ResultId = Convert.ToInt32(dataReader["ResultId"]);
                    result.ExamId = Convert.ToInt32(dataReader["ExamId"]);
                    result.SubjectId = Convert.ToInt32(dataReader["SubjectId"]);
                    result.ClassRoomId = Convert.ToInt32(dataReader["ClassRoomId"]);
                    result.StudentId = Convert.ToInt32(dataReader["StudentId"]);
                    result.Marks = Convert.ToInt32(dataReader["Marks"]);
                    result.ModifiedBy = Convert.ToInt32(dataReader["ModifiedBy"]);
                }
                return result;
            }
        }

        public int DeleteResult(int? id)
        {
            using (var connection = _context.CreateConnection())
            {
                var cmd = new SqlCommand("DeleteResult", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@ResultId", id);
                return cmd.ExecuteNonQuery();
            }

        }

        public List<Result> GetResult()
        {
            List<Result> results = new List<Result>();
            using (var connection = _context.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetResult", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var result = new Result();
                    {
                        result.ResultId = Convert.ToInt32(dataReader["ResultId"]);
                        result.StudentName = Convert.ToString(dataReader["StudentName"]);
                        result.SubjcetName = Convert.ToString(dataReader["SubjectName"]);
                        result.Type = Convert.ToInt32(dataReader["Type"]);
                        result.Marks = Convert.ToInt32(dataReader["Marks"]);

                        results.Add(result);
                    }
                }
                return results;
            }
        }


        public List<Result> GetTopperResult()
        {
            List<Result> results = new List<Result>();
            using (var connection = _context.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetTopperResult", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var result = new Result();
                    {
                        result.ClassRoomId = Convert.ToInt32(dataReader["ClassRoomId"]);
                        result.StudentId = Convert.ToInt32(dataReader["StudentId"]);
                        result.StudentName = Convert.ToString(dataReader["StudentName"]);
                        result.Section = Convert.ToString(dataReader["Section"]);
                        result.Type = Convert.ToInt32(dataReader["Type"]);
                        result.TotalMarks = Convert.ToInt32(dataReader["Total"]);
                        result.Percentage = Convert.ToDouble(dataReader["avreg"]);
                        results.Add(result);
                    }
                }
                return results;
            }
        }



        
        public List<Result> GetTopperResultById(int? id)
        {
            List<Result> results = new List<Result>();
            using (var connection = _context.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetTopperResultById", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@StudentId", id);
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var result = new Result();
                    {
                        result.StudentId = Convert.ToInt32(dataReader["StudentId"]);
                        result.StudentName = Convert.ToString(dataReader["StudentName"]);
                        result.SubjcetName = Convert.ToString(dataReader["SubjectName"]);
                        result.Section = Convert.ToString(dataReader["Section"]);
                        result.Type = Convert.ToInt32(dataReader["Type"]);
                        result.Marks = Convert.ToInt32(dataReader["Marks"]);
                        results.Add(result);
                    }
                   
                }
                return results;
            }
        }
    }
}
