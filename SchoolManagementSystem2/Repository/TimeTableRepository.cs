using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Extensions;
using SchoolManagementSystem2.Models;
using System.Data;
using System.Data.SqlClient;
using System.Xml;

namespace SchoolManagementSystem2.Repository
{
    public class TimeTableRepository:ITimeTableRepository
    {
      private readonly DbContext _context;
        public TimeTableRepository(DbContext context)
        {
            _context = context;
        }

        public PagedResult<TimeTable> GetTimeTableList(int pageNo, int pageSize)
        {
            List<TimeTable> timeTables = new List<TimeTable>();
            using (var connection = _context.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetTimeTableList", (SqlConnection)connection);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PageNumber", pageNo);
                cmd.Parameters.AddWithValue("@RowsOfPage", pageSize);
                SqlParameter TotalRecord = new SqlParameter();
                TotalRecord.ParameterName = "@TotalRecords";
                TotalRecord.SqlDbType = System.Data.SqlDbType.Int;
                TotalRecord.Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters.Add(TotalRecord);
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                connection.Open();
                DataSet ds = new DataSet();
                da.Fill(ds, "ds");
                connection.Close();

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    var timeTable = new TimeTable();
                    {
                        timeTable.TimeTableId = Convert.ToInt32(ds.Tables[0].Rows[i]["TimeTableId"]);
                        timeTable.Day = Convert.ToString(ds.Tables[0].Rows[i]["Day"]);
                        timeTable.Time = Convert.ToString(ds.Tables[0].Rows[i]["Time"]);
                        timeTable.SubjectName = Convert.ToString(ds.Tables[0].Rows[i]["Sname"]);
                        timeTable.TeacherName = Convert.ToString(ds.Tables[0].Rows[i]["Tname"]);
                        timeTables.Add(timeTable);
                    }
                }
                int TotalRecords = int.Parse(cmd.Parameters["@TotalRecords"].Value.ToString());
                return timeTables.GetPaged<TimeTable>(TotalRecords, pageNo, pageSize, "");
            }


        }


        public int InsertupdateTimeTable(TimeTable Tt)
        {
            using (var connection = _context.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("InsertupdateTimeTable", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@TimeTableId", Tt.TimeTableId);
                cmd.Parameters.AddWithValue("@Day", Tt.Day);
                cmd.Parameters.AddWithValue("@Time", Tt.Time);
                cmd.Parameters.AddWithValue("@SubjectId",Tt.SubjectId);
                cmd.Parameters.AddWithValue("@TeacherId", Tt.TeacherId);
                cmd.Parameters.AddWithValue("@UserId", Tt.CreatedBy);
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

        public TimeTable GetTimeTableById(int? id)
        {
            TimeTable timeTable = new TimeTable();
            using (var connection =_context.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetTimeTableById", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@TimeTableId", id);
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    timeTable.TimeTableId = Convert.ToInt32(dataReader["TimeTableId"]);
                    timeTable.Day = Convert.ToString(dataReader["Day"]);
                    timeTable.Time = Convert.ToString(dataReader["Time"]);
                    timeTable.SubjectId = Convert.ToInt32(dataReader["SubjectId"]);
                    timeTable.TeacherId = Convert.ToInt32(dataReader["TeacherId"]);
                    timeTable.ModifiedBy = Convert.ToInt32(dataReader["ModifiedBy"]);
                }
                return timeTable;
            }

        }


        public int DeleteTimeTableById(int? id)
        {
            using (var connection = _context.CreateConnection())
            {
                var cmd = new SqlCommand("DeleteTimeTableById", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TimeTableId", id);
                return cmd.ExecuteNonQuery();
            }

        }


        public List<TimeTable> GetTimeTable()
        {
            List<TimeTable> timeTables = new List<TimeTable>();
            using (var connection = _context.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetTimeTable", (SqlConnection)connection);

                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var timeTable = new TimeTable();
                    {
                        timeTable.TimeTableId = Convert.ToInt32(dataReader["TimeTableId"]);
                        timeTable.TeacherName = Convert.ToString(dataReader["TeacherName"]);
                        timeTable.Time = Convert.ToString(dataReader["Time"]);
                        timeTable.SubjectName = Convert.ToString(dataReader["SubjectName"]);
                        timeTable.Day = Convert.ToString(dataReader["Day"]);

                        timeTables.Add(timeTable);
                    }
                }
                return timeTables;
            }


        }
    }

 

}
