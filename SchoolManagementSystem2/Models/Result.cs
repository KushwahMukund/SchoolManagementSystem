using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;
namespace SchoolManagementSystem2.Models
{
    public class Result
    {
        public int ResultId { get; set; }
        public List<Student> Students { get; set; }  
        public List<Subject> Subjects { get; set; }
        public List<Exam> exams { get; set; }

        
        public double Percentage { get; set; }

        public int TotalMarks { get; set; }

        [Display(Name ="Class")]
        public List<ClassRoom> ClassRooms { get; set; }
        public int ClassRoomId { get; set; }
        public string Section { get; set; }
        public string Grade { get; set; }
        public string StudentName { get; set; }
        
        public string SubjcetName { get; set; }
        public int Type { get; set; }
          
        

        public string ExamName { get; set; }

        [Display(Name = "Exam")]
        public string ExamTypeDescription
        {
            get
            {
                return Convert.ToString(Enum.Parse(typeof(ExamTypeEnum), Convert.ToString(Type)));
            }
        }
        public int StudentId { get; set; }
        public int ExamId { get; set; }
        public int SubjectId { get; set; }

        [Required(ErrorMessage="Required Field")]
        public int Marks { get; set; }
        public Boolean IsDelete { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }

    }
}
