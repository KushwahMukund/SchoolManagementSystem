using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem2.Models
{
    public class Teacher : IValidatableObject
    {
        public static readonly string[] GenderOptions = { "Male", "Female" };
        public static readonly string[] DesignationOptions = { "PRT", "TGT", "PGT", "Principal" };
        public static readonly string[] EmploymentTypeOptions = { "Full-Time", "Part-Time", "Contract" };
        public static readonly string[] StatusOptions = { "Active", "Inactive", "On Leave" };
        public static readonly string[] BloodGroupOptions = { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };

        public int TeacherId { get; set; }

        [Display(Name = "Employee ID")]
        [StringLength(50, ErrorMessage = "Employee ID cannot exceed 50 characters")]
        public string? EmployeeId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Email Address")]
        [Display(Name = "Email Address")]
        [RegularExpression(@"^[a-zA-Z0-9+_.-]+@[a-zA-Z0-9.-]+$")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? Password { get; set; } = string.Empty;

        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "Password and Confirmation Password must match.")]
        public string? ConfirmPassword { get; set; } = string.Empty;

        // Legacy compatibility property
        public string? ComfermPassword
        {
            get => ConfirmPassword;
            set => ConfirmPassword = value;
        }

        [Required(ErrorMessage = "Please enter Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select Status")]
        public string Status { get; set; } = "Active";

        public bool AttendanceStatus { get; set; }

        [Required(ErrorMessage = "Please enter Date of Birth")]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        public string DOB => DateOfBirth.ToString("dd/MM/yyyy");

        [Required(ErrorMessage = "Please select Gender")]
        [DisplayName("Gender")]
        public string Sex { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Address")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Phone Number")]
        public string Phone { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Designation cannot exceed 50 characters")]
        public string? Designation { get; set; } = string.Empty;

        [StringLength(150, ErrorMessage = "Specialization cannot exceed 150 characters")]
        public string? Specialization { get; set; } = string.Empty;

        [StringLength(150, ErrorMessage = "Qualification cannot exceed 150 characters")]
        public string? Qualification { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select Employment Type")]
        [Display(Name = "Employment Type")]
        [StringLength(50, ErrorMessage = "Employment Type cannot exceed 50 characters")]
        public string EmploymentType { get; set; } = string.Empty;

        [Display(Name = "Emergency Contact")]
        [StringLength(20, ErrorMessage = "Emergency Contact cannot exceed 20 characters")]
        public string? EmergencyContact { get; set; } = string.Empty;

        [Display(Name = "Blood Group")]
        [StringLength(10, ErrorMessage = "Blood Group cannot exceed 10 characters")]
        public string? BloodGroup { get; set; } = string.Empty;

        public List<Subject>? Subjects { get; set; }

        public string? Image { get; set; } = string.Empty;
        public DateTime DateOfJoining { get; set; } = DateTime.Now;
        public bool IsDelete { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (TeacherId <= 0)
            {
                if (string.IsNullOrWhiteSpace(Password))
                {
                    yield return new ValidationResult("Please enter Password", new[] { nameof(Password) });
                }

                if (string.IsNullOrWhiteSpace(ConfirmPassword))
                {
                    yield return new ValidationResult("Please enter Confirm Password", new[] { nameof(ConfirmPassword) });
                }
            }
            else if (!string.IsNullOrWhiteSpace(Password) && !string.Equals(Password, ConfirmPassword, StringComparison.Ordinal))
            {
                yield return new ValidationResult("Password and Confirmation Password must match.", new[] { nameof(ConfirmPassword) });
            }
        }
    }
}
