using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem2.Models
{
    public enum ForgotPasswordStep
    {
        VerifyEmail = 1,
        VerifyOtp = 2,
        ResetPassword = 3
    }

    public class ForgotPasswordViewModel : IValidatableObject
    {
        public ForgotPasswordStep Step { get; set; } = ForgotPasswordStep.VerifyEmail;

        [Required(ErrorMessage = "Please enter Email Address")]
        [Display(Name = "Email Address")]
        [RegularExpression(@"^[a-zA-Z0-9+_.-]+@[a-zA-Z0-9.-]+$", ErrorMessage = "Please enter a valid Email Address")]
        [EmailAddress(ErrorMessage = "Please enter a valid Email Address")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "OTP")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Please enter the 6-digit OTP.")]
        public string? Otp { get; set; }

        [Display(Name = "New Password")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }

        [Display(Name = "Confirm Password")]
        [Compare("NewPassword", ErrorMessage = "New Password and Confirm Password must match.")]
        [DataType(DataType.Password)]
        public string? ConfirmPassword { get; set; }

        public int OtpRemainingSeconds { get; set; }
        public bool HideResendButton { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Step == ForgotPasswordStep.VerifyOtp)
            {
                if (string.IsNullOrWhiteSpace(Otp) || Otp.Trim().Length != 6)
                {
                    yield return new ValidationResult("Please enter the 6-digit OTP sent to your email.", new[] { nameof(Otp) });
                }
            }
            else if (Step == ForgotPasswordStep.ResetPassword)
            {
                if (string.IsNullOrWhiteSpace(NewPassword) || NewPassword.Trim().Length < 6)
                {
                    yield return new ValidationResult("Password must be at least 6 characters long.", new[] { nameof(NewPassword) });
                }

                if (string.IsNullOrWhiteSpace(ConfirmPassword))
                {
                    yield return new ValidationResult("Please enter Confirm Password.", new[] { nameof(ConfirmPassword) });
                }
                else if (!string.Equals(NewPassword?.Trim(), ConfirmPassword?.Trim(), StringComparison.Ordinal))
                {
                    yield return new ValidationResult("New Password and Confirm Password must match.", new[] { nameof(ConfirmPassword) });
                }
            }
        }
    }
}
