using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem2.Models
{
    public class Subject
    {
        [Key]
        public int SubjectId { get; set; }

        [Required(ErrorMessage = "Required field")]
        [RegularExpression(@".*\S.*", ErrorMessage = "Subject Code cannot be empty or whitespace")]
        [StringLength(50, ErrorMessage = "Subject Code cannot exceed 50 characters")]
        [DisplayName("Subject Code")]
        public string SubjectCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Required field")]
        [DisplayName("Subject Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Required field")]
        public int Grade { get; set; }

        [Required(ErrorMessage = "Required field")]
        [DisplayName("Subject Type")]
        public string SubjectType { get; set; } = "Core";

        [Required(ErrorMessage = "Required field")]
        public string Status { get; set; } = "Active";

        [Required(ErrorMessage = "Required field")]
        public string Description { get; set; } = string.Empty;

        public Boolean IsDelete { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
    }
}
