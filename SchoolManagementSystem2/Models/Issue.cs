
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem2.Models
{
    public class Issue
    {
        public int IssueId { get; set; }
       
        [Required(ErrorMessage = "Please select Student")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Student")]
        public int StudentId { get; set; }
        public List<Student> Students { get; set; }

        [Required(ErrorMessage = "Please enter Issue Type")]
        public string Type { get; set; }
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter Details")]
        public string Details { get; set; }
        [DisplayName("Resolve")]
        public Boolean IsResolved { get; set; }
        public Boolean IsDelete { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
    }
}
