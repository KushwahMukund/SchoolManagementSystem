//using Microsoft.Build.Framework;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem2.Models
{
    public class TimeTable
    {
        public int TimeTableId { get; set; }

        public List<Teacher> teachers { get; set; }
        public string  Day { get; set; }
        public string Time { get; set; }

        [Display(Name ="Subject")]
        public string SubjectName { get; set; }
        public int TeacherId { get; set; }
        [Display(Name = "Teacher")]
        public string TeacherName { get; set; }
        public int SubjectId { get; set; }
        public List<Subject> Subjects { get; set; }
        public Boolean IsDelete { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
    }
}
