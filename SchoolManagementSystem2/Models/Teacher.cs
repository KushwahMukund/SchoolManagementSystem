//using Microsoft.Build.Framework;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;


namespace SchoolManagementSystem2.Models
{
    public class Teacher
    {
        #region "Properties"
        public int TeacherId { get; set; }

       
        [Required(ErrorMessage = "Please enter Email Address")]
        [Display(Name = "Email Address")]
        [RegularExpression(@"^[a-zA-Z0-9+_.-]+@[a-zA-Z0-9.-]+$")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter Password")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Please enter Confirm Password")]
        [Compare("Password", ErrorMessage = "Password and Confirmation Password must match.")]
        public string ComfermPassword { get; set; }

        [Required(ErrorMessage = "Please enter Name")]
        public string Name { get; set; }

        public bool Status { get; set; }

        [Required(ErrorMessage = "Please enter Date of Birth")]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }
        public string DOB
        {
            get
            {
                return DateOfBirth.ToString("dd/MM/yyyy");
            }
        }

        [Required(ErrorMessage = "Please select Gender")]
        [DisplayName("Gender")]
        public string Sex { get; set; }

        [Required(ErrorMessage = "Please enter Address")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Please enter Phone Number")]
        public string Phone { get; set; }
        public string Image { get; set; }
        public DateTime DateOfJoining { get; set; } = DateTime.Now;
        public Boolean IsDelete { get; set; }
        public DateTime CreatedDate { get; set; }=DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; }= DateTime.Now;
        public int ModifiedBy { get; set; }

        #endregion

    }
}
