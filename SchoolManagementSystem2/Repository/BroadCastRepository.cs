
using SchoolManagementSystem2.Extensions;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Models;
using System.Data;
using System.Data.SqlClient;





namespace SchoolManagementSystem2.Repository
{
    public class BroadCastRepository: IBroadCastRepository
    {
        private readonly DbContext _dbContext;
        public BroadCastRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }


         public PagedResult<BroadCast> GetBroadCastList(int pageNo, int PageSize)
        {
            List<BroadCast> broadCasts = new List<BroadCast>();   
            using (var connection = _dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetBroadCastList", (SqlConnection)connection);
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
                    var broadCast = new BroadCast();
                    {
                        broadCast.BroadCastId = Convert.ToInt32(ds.Tables[0].Rows[i]["BroadCastId"]);
                        broadCast.Message = Convert.ToString(ds.Tables[0].Rows[i]["Message"]);
                        broadCast.IsTeacher = Convert.ToBoolean(ds.Tables[0].Rows[i]["IsTeacher"]);
                        broadCast.IsStudent = Convert.ToBoolean(ds.Tables[0].Rows[i]["IsStudent"]);
                        broadCast.Priority = Convert.ToInt32(ds.Tables[0].Rows[i]["Priority"]);
                        broadCast.StartDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["StartDate"]);
                        broadCast.EndDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["EndDate"]);
                        broadCasts.Add(broadCast);
                    }
                }
                int TotalRecords = int.Parse(cmd.Parameters["@TotalRecords"].Value.ToString());
                return broadCasts.GetPaged<BroadCast>(TotalRecords, pageNo, PageSize, "");
            }
            
        }







        public List<BroadCast> GetBroadCastMessage()
        {
            List<BroadCast> broadCasts = new List<BroadCast>();
            using (var connection = _dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetBroadCastMessage", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var broadCast = new BroadCast();
                    {
                        broadCast.BroadCastId = Convert.ToInt32(dataReader["BroadCastId"]);
                        broadCast.Message = Convert.ToString(dataReader["Message"]);
                        broadCast.IsTeacher = Convert.ToBoolean(dataReader["IsTeacher"]);
                        broadCast.IsStudent = Convert.ToBoolean(dataReader["IsStudent"]);
                        broadCast.Priority = Convert.ToInt32(dataReader["Priority"]);
                        broadCast.StartDate = Convert.ToDateTime(dataReader["StartDate"]);
                        broadCast.EndDate = Convert.ToDateTime(dataReader["EndDate"]);
                        broadCast.CompleteTime = Convert.ToString(dataReader["CompleteTime"]);
                        broadCasts.Add(broadCast);
                    }
                }
                return broadCasts;
            }
        }








        public int InsertUpdateBroadCast(BroadCast Bc)
        {
            using (var connection = _dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("InsertBroadCast", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@BROADCASTID", Bc.BroadCastId);
                cmd.Parameters.AddWithValue("@Message", Bc.Message);
                cmd.Parameters.AddWithValue("@ISTEACHER",Bc.IsTeacher);
                cmd.Parameters.AddWithValue("@ISSTUDENT", Bc.IsStudent);
                cmd.Parameters.AddWithValue("@PRIORITY", Bc.Priority);
                cmd.Parameters.AddWithValue("@STARTDATE", Bc.StartDate);
                cmd.Parameters.AddWithValue("@ENDDATE", Bc.EndDate);
                cmd.Parameters.AddWithValue("@UserId", Bc.CreatedBy);
                SqlParameter outPutParameter = new SqlParameter();
                outPutParameter.ParameterName = "@RETURNID";
                outPutParameter.SqlDbType = System.Data.SqlDbType.Int;
                outPutParameter.Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters.Add(outPutParameter);
                cmd.ExecuteScalar();
                int test = int.Parse(cmd.Parameters["@RETURNID"].Value.ToString());
                return test;
            }

        }

        public BroadCast GetBroadById(int? id)
        {
            BroadCast broadCast = new BroadCast();
            using (var connection = _dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetBroadById", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@BROADCASTID", id);
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    broadCast.BroadCastId = Convert.ToInt32(dataReader["BroadCastId"]);
                    broadCast.Message = Convert.ToString(dataReader["Message"]);
                    broadCast.IsTeacher = Convert.ToBoolean(dataReader["IsTeacher"]);
                    broadCast.IsStudent = Convert.ToBoolean(dataReader["IsStudent"]);
                    broadCast.Priority = Convert.ToInt32(dataReader["Priority"]);
                    broadCast.StartDate = Convert.ToDateTime(dataReader["StartDate"]);
                    broadCast.EndDate = Convert.ToDateTime(dataReader["EndDate"]);
                    broadCast.ModifiedBy = Convert.ToInt32(dataReader["ModifiedBy"]);
                }
                return broadCast;
            }
        }

        public int DeleteBroadCast(int? id)
        {
            using (var connection = _dbContext.CreateConnection())
            {
                var cmd = new SqlCommand("DeleteBroadCast", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BroadCastId", id);
                return cmd.ExecuteNonQuery();
            }

        }


    }
}
