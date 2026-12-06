using System.Data.Common;
using System.Data.SqlClient;

namespace SchoolManagementSystem2.DataContext
{
    public class DbContext
    {
        private readonly string _connectionString;

        public DbContext(IConfiguration configuration)
        {
            var rawConnectionString = configuration.GetConnectionString("SchoolManagementSystem")
                                       ?? configuration.GetConnectionString("SchoolManagementSyetem")
                                       ?? "Server=localhost;Database=SchoolManagementSystem;Integrated Security=true;TrustServerCertificate=True";

            // Ensure TrustServerCertificate=True is present for modern SQL Server environments
            if (!rawConnectionString.Contains("TrustServerCertificate", StringComparison.OrdinalIgnoreCase))
            {
                var builder = new SqlConnectionStringBuilder(rawConnectionString)
                {
                    TrustServerCertificate = true
                };
                _connectionString = builder.ConnectionString;
            }
            else
            {
                _connectionString = rawConnectionString;
            }
        }

        public string ConnectionString => _connectionString;

        public virtual SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
