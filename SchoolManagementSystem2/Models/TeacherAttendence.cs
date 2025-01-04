namespace SchoolManagementSystem2.Models
{
    public class TeacherAttendence
    {
        public int AttendenceId { get; set; }
        public bool Status { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public List<Teacher> Teachers{get;set;}
        public int TeacherId { get; set; }
        public string Name { get; set; }
        public bool IsDelete { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
    }
}
