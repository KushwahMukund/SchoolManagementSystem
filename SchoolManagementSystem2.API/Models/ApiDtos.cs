using SchoolManagementSystem2.Models;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem2.API.Models
{
    public class LoginRequestDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        [Range(1, 3, ErrorMessage = "Role must be 1 (Admin), 2 (Teacher), or 3 (Student).")]
        public int Role { get; set; }
    }

    public class AuthUserDto
    {
        public int EntityId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? Image { get; set; }
        public List<RoleDetail> Permissions { get; set; } = new();
    }

    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public AuthUserDto User { get; set; } = new();
    }

    public class SendOtpRequestDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }

    public class VerifyOtpRequestDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(6, MinimumLength = 6)]
        public string Otp { get; set; } = string.Empty;

        [Required]
        public string ChallengeToken { get; set; } = string.Empty;
    }

    public class ResetPasswordRequestDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; } = string.Empty;

        [Required]
        [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        public string ResetToken { get; set; } = string.Empty;
    }

    public class AttendanceBulkRequestDto
    {
        [Range(1, int.MaxValue)]
        public int ClassRoomId { get; set; }

        public int? TeacherId { get; set; }

        [Required]
        [MinLength(1)]
        public List<StudentAttendanceItemDto> Students { get; set; } = new();
    }

    public class StudentAttendanceItemDto
    {
        [Range(1, int.MaxValue)]
        public int StudentId { get; set; }

        public bool Status { get; set; }
    }

    public class TeacherAttendanceBulkRequestDto
    {
        [Required]
        [MinLength(1)]
        public List<TeacherAttendanceItemDto> Teachers { get; set; } = new();
    }

    public class TeacherAttendanceItemDto
    {
        [Range(1, int.MaxValue)]
        public int TeacherId { get; set; }

        public bool Status { get; set; }
    }

    public class ResultBulkRequestDto
    {
        [Range(1, int.MaxValue)]
        public int ClassRoomId { get; set; }

        [Range(1, int.MaxValue)]
        public int StudentId { get; set; }

        [Range(1, int.MaxValue)]
        public int ExamId { get; set; }

        [Required]
        [MinLength(1)]
        public List<SubjectMarkItemDto> Subjects { get; set; } = new();
    }

    public class SubjectMarkItemDto
    {
        [Range(1, int.MaxValue)]
        public int SubjectId { get; set; }

        [Range(0, 100)]
        public double Marks { get; set; }
    }

    public class RolePermissionsSaveRequestDto
    {
        [Required]
        public List<RoleDetail> Details { get; set; } = new();
    }

    public class ClassRoomRequestDto
    {
        [Required(ErrorMessage = "Please enter Section")]
        public string Section { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select Grade")]
        public string Grade { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Teacher")]
        public int TeacherId { get; set; }
    }

    public class ClassRoomStudentRequestDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Class Room")]
        public int ClassRoomId { get; set; }

        [Required(ErrorMessage = "Please select at least one Student")]
        [MinLength(1)]
        public List<string> StudentIds { get; set; } = new();
    }

    public class IssueRequestDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Student")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Please enter Issue Type")]
        public string Type { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Details")]
        public string Details { get; set; } = string.Empty;

        public bool IsResolved { get; set; }
    }
}
