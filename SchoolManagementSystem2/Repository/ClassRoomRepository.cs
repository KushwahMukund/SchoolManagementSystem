using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Extensions;
using SchoolManagementSystem2.Models;
using System.Data.SqlClient;
using System.Data;

namespace SchoolManagementSystem2.Repository
{
    public class ClassRoomRepository:IClassRoomRepository
    {
        private readonly DbContext dbContext;
        public ClassRoomRepository(DbContext context)
        {
            dbContext = context;
        }


        public PagedResult<ClassRoom> GetClassroomList(int pageNo, int pageSize)
        {
            List<ClassRoom> classRooms = new List<ClassRoom>();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetClassroomList", (SqlConnection)connection);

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
                    var classRoom = new ClassRoom();
                    {
                        classRoom.ClassRoomId = Convert.ToInt32(ds.Tables[0].Rows[i]["ClassRoomId"]);
                        classRoom.Section = Convert.ToString(ds.Tables[0].Rows[i]["Section"]);
                        classRoom.Grade = Convert.ToString(ds.Tables[0].Rows[i]["Grade"]);
                        classRoom.Name = Convert.ToString(ds.Tables[0].Rows[i]["Name"]);
                        classRooms.Add(classRoom);
                    }
                }
                int TotalRecords = int.Parse(cmd.Parameters["@TotalRecords"].Value.ToString());
                return classRooms.GetPaged<ClassRoom>(TotalRecords, pageNo, pageSize, "");
            }


        }


        public int InsertUpdateClassRoom(ClassRoom Cr)
        {
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("InsertUpdateClassRoom", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@ClassRoomId", Cr.ClassRoomId);
                cmd.Parameters.AddWithValue("@Section", Cr.Section);
                cmd.Parameters.AddWithValue("@Grade", Cr.Grade);
                cmd.Parameters.AddWithValue("@TeacherId", Cr.TeacherId);
                cmd.Parameters.AddWithValue("@UserId", Cr.CreatedBy);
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


        public ClassRoom GetClassRoomById(int? id)
        {
            ClassRoom classRoom = new ClassRoom();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetClassRoomById", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@ClassRoomId", id);
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    classRoom.ClassRoomId = Convert.ToInt32(dataReader["ClassRoomId"]);
                    classRoom.Section = Convert.ToString(dataReader["Section"]);
                    classRoom.Grade = Convert.ToString(dataReader["Grade"]);
                    classRoom.TeacherId = Convert.ToInt32(dataReader["TeacherId"]);
                    classRoom.ModifiedBy = Convert.ToInt32(dataReader["ModifiedBy"]); 
                }
                return classRoom;
            }
        }

        public int DeleteClassRoom(int? id)
        {
            using (var connection = dbContext.CreateConnection())
            {
                var cmd = new SqlCommand("DeleteClassRoom", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ClassRoomId", id);
                return cmd.ExecuteNonQuery();
            }

        }


        public List<ClassRoom> GetClassRoomName()
        {
            List<ClassRoom> classRoom = new List<ClassRoom>();
            using (var connection = dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetClassRoomName", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var classRooms = new ClassRoom();
                    {
                        classRooms.ClassRoomId = Convert.ToInt32(dataReader["ClassRoomId"]);
                        classRooms.Section = Convert.ToString(dataReader["Section"]);
                        classRooms.Grade = Convert.ToString(dataReader["Grade"]);
                        classRooms.Name = Convert.ToString(dataReader["TeacherName"]);
                        classRoom.Add(classRooms);
                    }
                }
                return classRoom;
            }
        }

        



    }
}
