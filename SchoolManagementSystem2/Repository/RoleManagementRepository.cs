using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Models;
using System.Data;
using System.Data.SqlClient;

namespace SchoolManagementSystem2.Repository
{
    public class RoleManagementRepository : IRoleManagementRepository
    {
        private readonly DbContext _dbContext;
        public RoleManagementRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int InsertUpdateRole(int RoleType, int UserId,  int ScreenId, bool IsAdd, 
            bool IsEdit, bool IsDelete)
        {
            using (var connection = _dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("InsertUpdateRole", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                
                cmd.Parameters.AddWithValue("@RoleType", RoleType);
                cmd.Parameters.AddWithValue("@UserId", UserId);
                cmd.Parameters.AddWithValue("@ScreenId", ScreenId);
                cmd.Parameters.AddWithValue("@IsAdd", IsAdd);
                cmd.Parameters.AddWithValue("@IsEdit", IsEdit);
                cmd.Parameters.AddWithValue("@IsDelete", IsDelete);
                return cmd.ExecuteNonQuery();

            }

        }


        public RoleManagement GetRoleManagementListByRoleType(int? id)
        {
            
            List<RoleDetail> roleDetails = new List<RoleDetail>();
            RoleManagement roleManagements = new RoleManagement();
            using (var connection = _dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("[GetRoleManagementListByRoleType]", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RoleType", id);
                connection.Open();
                
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var roleDetail = new RoleDetail();
                    {
                        //roleManagement.RoleType = Convert.ToInt32(dataReader["RoleType"]);
                        roleDetail.ScreenId = Convert.ToInt32(dataReader["ScreenId"]);
                        roleDetail.IsAdd = Convert.ToBoolean(dataReader["IsAdd"]);
                        roleDetail.IsEdit = Convert.ToBoolean(dataReader["IsEdit"]);
                        roleDetail.IsDelete = Convert.ToBoolean(dataReader["IsDelete"]);

                    }

                    roleDetails.Add(roleDetail);
                        //roleManagements.Add(roleManagement); 
                            
                    }
                }
               
                roleManagements.RoleDetails = roleDetails ?? new List<RoleDetail>();
                return roleManagements;
            }


        public RoleManagement GetRoleManagementList()
        {

            List<RoleDetail> roleDetails = new List<RoleDetail>();
            RoleManagement roleManagements = new RoleManagement();
            using (var connection = _dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("[GetRoleManagementList]", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                
                connection.Open();

                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var roleDetail = new RoleDetail();
                    {
                        roleDetail.ScreenId = Convert.ToInt32(dataReader["ScreenId"]);
                        roleDetail.IsAdd = Convert.ToBoolean(dataReader["IsAdd"]);
                        roleDetail.IsEdit = Convert.ToBoolean(dataReader["IsEdit"]);
                        roleDetail.IsDelete = Convert.ToBoolean(dataReader["IsDelete"]);

                    }

                    roleDetails.Add(roleDetail);

                }
            }

            roleManagements.RoleDetails = roleDetails;
            return roleManagements;
        }

    }
    }

