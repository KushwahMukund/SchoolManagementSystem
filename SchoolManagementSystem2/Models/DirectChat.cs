namespace SchoolManagementSystem2.Models
{
    public class DirectChat
    {
        public int ChatId { get; set; }
        public int TeacherId { get; set; }

        public string Message { get; set; }
        public DateTime Date { get; set; }
        public string DOB
        {
            get
            {
                return Date.ToString("dd/MM/yyyy");
            }
        }
        public List<Teacher> Teachers { get; set; }
        public string TeacherName { get; set; }

        public string TeacherImage { get; set; }
        
    }
}
