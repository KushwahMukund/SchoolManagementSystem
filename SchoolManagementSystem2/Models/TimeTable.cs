using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem2.Models
{
    public class TimeTable
    {
        public int TimeTableId { get; set; }

        public List<Teacher>? Teachers { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public List<Teacher>? teachers
        {
            get => Teachers;
            set => Teachers = value;
        }

        [Required(ErrorMessage = "Please select Day")]
        public string Day { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select Time")]
        public string Time { get; set; } = string.Empty;

        [Display(Name = "Subject")]
        public string? SubjectName { get; set; }

        [Required(ErrorMessage = "Please select Teacher")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Teacher")]
        public int TeacherId { get; set; }

        [Display(Name = "Teacher")]
        public string? TeacherName { get; set; }

        [Required(ErrorMessage = "Please select Subject")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Subject")]
        public int SubjectId { get; set; }

        public List<Subject>? Subjects { get; set; }
        public bool IsDelete { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
    }
}
