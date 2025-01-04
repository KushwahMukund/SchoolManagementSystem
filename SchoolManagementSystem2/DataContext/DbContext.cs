using System.Data.Common;
using System.Data.SqlClient;

namespace SchoolManagementSystem2.DataContext
{
    public class DbContext
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        public DbContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("SchoolManagementSyetem");
        }
        public DbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}


