using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace SchoolManagementSystem2.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [Display(Name = "Email Address")]
        [RegularExpression(@"^[a-zA-Z0-9+_.-]+@[a-zA-Z0-9.-]+$")]
        [EmailAddress]
        public string Email { get; set; }
        public string Password { get; set; }
        [Compare("Password", ErrorMessage = "Password and Confirmation Password must match.")]
        public string ConfirmPassword { get; set; }
        public string Name { get; set; }
        [Display(Name = "Parents")]
        public string ParentName { get; set; }
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }
        public string DOB { get
            {
                return DateOfBirth.ToString("dd/MM/yyyy");
            } 
        }
        public string Sex { get; set; }

        public string Image { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public DateTime DateOfJoining { get; set; } = DateTime.Now;
        public bool Status { get; set; }

        public Boolean IsDelete { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
    }
}
