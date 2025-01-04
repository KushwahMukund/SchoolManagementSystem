
using System.ComponentModel;

namespace SchoolManagementSystem2.Models
{
    public class Issue
    {
        public int IssueId { get; set; }
       
        public int StudentId { get; set; }
        public List<Student> Students { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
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
