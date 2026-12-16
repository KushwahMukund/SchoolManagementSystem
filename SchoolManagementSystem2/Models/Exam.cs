using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem2.Models
{
    public class Exam
    {
        public int ExamId { get; set; }

        [Required(ErrorMessage = "Please select Exam Date")]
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

        [Required(ErrorMessage = "Please enter Exam Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please select Exam Type")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select Exam Type")]
        public int Type { get; set; }

        public string ExamTypeDescription
        {
            get
            {
                return Enum.IsDefined(typeof(ExamTypeEnum), Type)
                    ? ((ExamTypeEnum)Type).ToString()
                    : Type.ToString();
            }
        }
        public bool IsDelete { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }

    }
}
