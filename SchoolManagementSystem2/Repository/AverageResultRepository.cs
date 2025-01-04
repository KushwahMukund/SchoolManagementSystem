using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Models;
using System.Data;
using System.Data.SqlClient;

namespace SchoolManagementSystem2.Repository
{
    public class AverageResultRepository: IAverageResultRepository
    {
        private readonly DbContext _context;
        public AverageResultRepository(DbContext context)
        {
            _context = context;
        }

        public AverageResult GetAverageResult()
        {
            AverageResult avgResult = new AverageResult();
            using (var connection = _context.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("GetAverageResult", (SqlConnection)connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                
                SqlDataReader dataReader = cmd.ExecuteReader();
                var years = new List<string>();
                var avgTenth = new List<decimal>();
                var avgTwelve = new List<decimal>();
                while (dataReader.Read())
                {
                    years.Add(Convert.ToString(dataReader["YR"]));
                    avgTenth.Add(Convert.ToDecimal(dataReader["TENTH"]));

                    avgTwelve.Add(Convert.ToDecimal(dataReader["FOURTH"]) );

                    //avgTwelve.Add(Convert.ToDecimal(dataReader["FOURTH"]));
                    avgResult.Year = years;
                    avgResult.AverageTenthPassStudent = avgTenth;
                    avgResult.AverageTwelvethPassStudent = avgTwelve;


                }
                return avgResult;
            }
        }


    }
}
