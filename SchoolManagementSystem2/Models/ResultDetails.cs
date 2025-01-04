namespace SchoolManagementSystem2.Models
{
    public class ResultDetails
    {
        public AverageResult AverageResult { get; set; }
        public List<Result> Result { get; set; }

        public List<Teacher> Teachers { get; set; }
    }
}
