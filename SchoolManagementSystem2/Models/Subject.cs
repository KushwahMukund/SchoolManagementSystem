using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem2.Models
{
    public class Subject
    {
        [Key]
        public int SubjectId { get; set; }
        [Required(ErrorMessage ="Required field")]
        [DisplayName("Subject Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Required field")]
        
        public int Grade { get; set; }



        [Required(ErrorMessage = "Required field")]
        public string Description { get; set; }
        public Boolean IsDelete { get; set; }
        public DateTime CreatedDate { get;set;} =DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
    }
}
