using System.Data.SqlClient;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Models;
using System.Data;
using SchoolManagementSystem2.Extensions;
using DocumentFormat.OpenXml.InkML;

namespace SchoolManagementSystem2.Repository
{
    
    public class IssueRepository:IIssueRepository
    {
        private readonly DbContext _dbContext;
        public IssueRepository(DbContext dbContext)
        {
            _dbContext = dbContext; 
        }
        public int InsertUpdateIssue(Issue S)
        {
            using (var connection = _dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("InsertUpdateIssue", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@IssueId", S.IssueId);
                cmd.Parameters.AddWithValue("@STUDENTID", S.StudentId);
                cmd.Parameters.AddWithValue("@TYPE", S.Type);
                cmd.Parameters.AddWithValue("@DETAILS", S.Details);
                cmd.Parameters.AddWithValue("@ISRESOLVE", S.IsResolved);
                cmd.Parameters.AddWithValue("@USERID", S.CreatedBy);
                SqlParameter outputparamer = new SqlParameter();
                outputparamer.ParameterName = "@ReturnId";
                outputparamer.SqlDbType = System.Data.SqlDbType.Int;
                outputparamer.Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters.Add(outputparamer);
                cmd.ExecuteNonQuery();
                int test = int.Parse(cmd.Parameters["@ReturnId"].Value.ToString());
                return test;
                
            }
           
        }

        public PagedResult<Issue> GetIssueList(int pageNo, int pageSize)
        {
            List<Issue> issues = new List<Issue>();
            using (var connection = _dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetIssueList", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PageNumber", pageNo);
                cmd.Parameters.AddWithValue("@RowsOfPage", pageSize);
                
                SqlParameter outputparameter = new SqlParameter();
                outputparameter.ParameterName = "@TotalRecords";
                outputparameter.SqlDbType = System.Data.SqlDbType.Int;
                outputparameter.Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters.Add(outputparameter);
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                connection.Open();
                DataSet ds = new DataSet();
                da.Fill(ds, "ds");
                connection.Close();
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    var issue = new Issue();
                    {
                        issue.IssueId = Convert.ToInt32(ds.Tables[0].Rows[i]["IssueId"]);
                        issue.Name = Convert.ToString(ds.Tables[0].Rows[i]["Name"]);
                        issue.Type = Convert.ToString(ds.Tables[0].Rows[i]["type"]);
                        issue.IsResolved = Convert.ToBoolean(ds.Tables[0].Rows[i]["IsResolve"]);
                        issues.Add(issue);
                    }
                }
                int TotalRecords = int.Parse(cmd.Parameters["@TotalRecords"].Value.ToString());
                return issues.GetPaged<Issue>(TotalRecords, pageNo, pageSize, "");
            }


        }

        public int DeleteIssue(int? id)
        {
            using (var connection = _dbContext.CreateConnection())
            {
                var cmd = new SqlCommand("DeleteIssue", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IssueId", id);
                return cmd.ExecuteNonQuery();
            }

        }

        

        public Issue GetIssueById(int? id)
        {
            Issue issue = new Issue();
            using (var connection = _dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetIssueById", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                cmd.Parameters.AddWithValue("@IssueId", id);
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    issue.IssueId = Convert.ToInt32(dataReader["IssueId"]);
                    issue.StudentId = Convert.ToInt32(dataReader["StudentId"]);
                    issue.Type = Convert.ToString(dataReader["Type"]);
                    issue.Details = Convert.ToString(dataReader["Details"]);
                    issue.IsResolved = Convert.ToBoolean(dataReader["IsResolve"]);
                    issue.ModifiedBy = Convert.ToInt32(dataReader["ModifiedBy"]);
                }
                return issue;
            }
        }

        public List<Issue> GetIssue()
        {
            List<Issue> issues = new List<Issue>();
            using (var connection = _dbContext.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetIssue", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    var issue = new Issue();
                    {
                        issue.IssueId = Convert.ToInt32(dataReader["IssueId"]);
                        issue.Name = Convert.ToString(dataReader["StudentName"]);
                        issue.Type = Convert.ToString(dataReader["Type"]);
                        issue.IsResolved = Convert.ToBoolean(dataReader["IsResolve"]);

                        issues.Add(issue);
                    }
                }
                return issues;
            }
        }
    }
}
