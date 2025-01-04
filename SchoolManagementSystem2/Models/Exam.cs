using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem2.Models
{
    public class Exam
    {
        public int ExamId { get; set; }
        [Display(Name = "Exam Date")]
        public DateTime Date { get; set; }
        [Display(Name = "Name")]

        public string ExamDate
        {
            get
            {
                return Date.ToString("dd/MM/yyyy");
            }
        }
        public string Name { get; set; }
        public int Type { get; set; }

        public string ExamTypeDescription { get 
            {
                return Convert.ToString(Enum.Parse(typeof(ExamTypeEnum), Convert.ToString(Type)));
            }
        }
        public bool IsDelete { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }

    }
}
