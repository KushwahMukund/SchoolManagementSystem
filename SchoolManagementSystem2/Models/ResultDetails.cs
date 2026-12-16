namespace SchoolManagementSystem2.Models
{
    public class ResultDetails
    {
        public AverageResult AverageResult { get; set; }
        public List<Result> Result { get; set; }

        public List<Teacher> Teachers { get; set; }

        public int SelectedExamType { get; set; } = (int)ExamTypeEnum.Quarterly;

        public AdminDashboardViewModel Dashboard { get; set; } = new();
    }
}
