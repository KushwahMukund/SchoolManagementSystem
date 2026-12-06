using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem2.Models
{
    public class Student : IValidatableObject
    {
        public static readonly string[] StudentStatusOptions = { "Active", "Inactive", "Transferred" };
        public static readonly string[] BloodGroupOptions = { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
        public static readonly string[] ClassSuggestions =
        {
            "Class 1", "Class 2", "Class 3", "Class 4", "Class 5", "Class 6",
            "Class 7", "Class 8", "Class 9", "Class 10", "Class 11", "Class 12"
        };
        public static readonly string[] SectionSuggestions = { "A", "B", "C", "D" };

        public int StudentId { get; set; }

        [Required(ErrorMessage = "Please enter Admission Number")]
        [Display(Name = "Admission Number")]
        [StringLength(50, ErrorMessage = "Admission Number cannot exceed 50 characters")]
        public string AdmissionNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Admission Date")]
        [Display(Name = "Admission Date")]
        public DateTime? AdmissionDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Please enter Class")]
        [StringLength(50, ErrorMessage = "Class cannot exceed 50 characters")]
        public string Class { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Section")]
        [StringLength(20, ErrorMessage = "Section cannot exceed 20 characters")]
        public string Section { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Roll Number")]
        [Display(Name = "Roll Number")]
        [StringLength(30, ErrorMessage = "Roll Number cannot exceed 30 characters")]
        public string RollNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Academic Year")]
        [Display(Name = "Academic Year")]
        [StringLength(20, ErrorMessage = "Academic Year cannot exceed 20 characters")]
        public string AcademicYear { get; set; } = "2026-27";

        [Required(ErrorMessage = "Please enter Email Address")]
        [Display(Name = "Email Address")]
        [RegularExpression(@"^[a-zA-Z0-9+_.-]+@[a-zA-Z0-9.-]+$")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? Password { get; set; } = string.Empty;

        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "Password and Confirmation Password must match.")]
        public string? ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Parent's Name")]
        [Display(Name = "Parents")]
        public string ParentName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Father Phone")]
        [Display(Name = "Father Phone")]
        [StringLength(20, ErrorMessage = "Father Phone cannot exceed 20 characters")]
        public string FatherPhone { get; set; } = string.Empty;

        [Display(Name = "Mother Phone")]
        [StringLength(20, ErrorMessage = "Mother Phone cannot exceed 20 characters")]
        public string? MotherPhone { get; set; } = string.Empty;

        [Display(Name = "Guardian Name")]
        [StringLength(150, ErrorMessage = "Guardian Name cannot exceed 150 characters")]
        public string? GuardianName { get; set; } = string.Empty;

        [Display(Name = "Guardian Relationship")]
        [StringLength(50, ErrorMessage = "Guardian Relationship cannot exceed 50 characters")]
        public string? GuardianRelationship { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Emergency Contact")]
        [Display(Name = "Emergency Contact")]
        [StringLength(20, ErrorMessage = "Emergency Contact cannot exceed 20 characters")]
        public string EmergencyContact { get; set; } = string.Empty;

        [Display(Name = "Blood Group")]
        [StringLength(10, ErrorMessage = "Blood Group cannot exceed 10 characters")]
        public string? BloodGroup { get; set; } = string.Empty;

        [Display(Name = "Previous School")]
        [StringLength(200, ErrorMessage = "Previous School cannot exceed 200 characters")]
        public string? PreviousSchool { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select Student Status")]
        [Display(Name = "Student Status")]
        [StringLength(20, ErrorMessage = "Student Status cannot exceed 20 characters")]
        public string StudentStatus { get; set; } = "Active";

        [Required(ErrorMessage = "Please enter Date of Birth")]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }
        public string DOB => DateOfBirth.ToString("dd/MM/yyyy");

        [Required(ErrorMessage = "Please select Gender")]
        [Display(Name = "Gender")]
        public string Sex { get; set; } = string.Empty;

        public string? Image { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Address")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Phone Number")]
        public string Phone { get; set; } = string.Empty;
        public DateTime DateOfJoining { get; set; } = DateTime.Now;
        public bool Status { get; set; }

        public bool IsDelete { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StudentId <= 0)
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
