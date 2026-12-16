using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Extensions;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Email;
using SchoolManagementSystem2.Services.Security;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SchoolManagementSystem2.Controllers
{
    public class LoginController : Controller
    {
        private const string SessionForgotEmail = "ForgotPassword_Email";
        private const string SessionForgotOtp = "ForgotPassword_Otp";
        private const string SessionForgotExpiry = "ForgotPassword_OtpExpiryTicks";
        private const string SessionForgotAttempts = "ForgotPassword_OtpAttempts";
        private const string SessionForgotVerified = "ForgotPassword_OtpVerified";
        private const string SessionForgotJustSent = "ForgotPassword_OtpJustSent";

        private readonly ILoginRepository _loginRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly ITeacherAttendenceRepository _teacherAttendenceRepository;
        private readonly IRoleManagementRepository _roleManagementRepository;
        private readonly IPasswordHasherService _passwordHasher;
        private readonly IEmailService? _emailService;
        private readonly ILogger<LoginController> _logger;
        private readonly IConfiguration _configuration;

        public LoginController(
            ILoginRepository loginRepository,
            IStudentRepository studentRepository,
            ITeacherAttendenceRepository teacherAttendenceRepository,
            IRoleManagementRepository roleManagementRepository,
            IPasswordHasherService passwordHasher,
            ILogger<LoginController> logger,
            IConfiguration configuration,
            IEmailService? emailService = null)
        {
            _loginRepository = loginRepository;
            _studentRepository = studentRepository;
            _teacherAttendenceRepository = teacherAttendenceRepository;
            _roleManagementRepository = roleManagementRepository;
            _passwordHasher = passwordHasher;
            _logger = logger;
            _configuration = configuration;
            _emailService = emailService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                if (string.IsNullOrEmpty(HttpContext.Session.GetString("RoleType")))
                {
                    var role = User.FindFirst("RoleType")?.Value ?? User.FindFirst(ClaimTypes.Role)?.Value ?? "Admin";
                    var name = User.Identity?.Name ?? "Administrator";
                    var entityIdStr = User.FindFirst("EntityId")?.Value;
                    int.TryParse(entityIdStr, out int entityId);
                    await PopulateSessionDataAsync(role, name, entityId);
                }
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Login login)
        {
            login.Email = login.Email?.Trim();
            login.Password = login.Password?.Trim();

            if (string.IsNullOrWhiteSpace(login.Email) || string.IsNullOrWhiteSpace(login.Password) || login.Role == 0)
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Please fill in all required credentials.";
                return View(login);
            }

            var session = HttpContext.Session;

            // Simple brute-force throttle per session
            int failedAttempts = session.GetInt32("FailedLoginAttempts") ?? 0;
            if (failedAttempts >= 5)
            {
                _logger.LogWarning("Too many failed login attempts for {Email}", login.Email);
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Too many failed login attempts. Please wait a moment and try again.";
                return View(login);
            }

            // Role 1 = Admin
            if (login.Role == 1)
            {
                var configuredAdminEmail = _configuration["AdminUser:Email"] ?? "Admin@gmail.com";
                var configuredAdminPassword = _configuration["AdminUser:Password"] ?? "Admin123";

                bool isAdminMatch = string.Equals(login.Email, configuredAdminEmail, StringComparison.OrdinalIgnoreCase) &&
                                   (login.Password == configuredAdminPassword || _passwordHasher.VerifyPassword(login.Password, configuredAdminPassword, out _));

                if (isAdminMatch)
                {
                    session.Remove("FailedLoginAttempts");
                    await SignInUserAsync(login.Email, "Administrator", "Admin", null);
                    await PopulateSessionDataAsync("Admin", "Admin", 0);
                    return RedirectToAction("Index", "Home");
                }

                var adminUser = await _loginRepository.GetAdminByEmailAsync(login.Email);
                if (adminUser != null && !string.IsNullOrEmpty(adminUser.Password))
                {
                    bool isDbAdminValid = _passwordHasher.VerifyPassword(login.Password, adminUser.Password, out bool needsRehash);
                    if (isDbAdminValid)
                    {
                        if (needsRehash)
                        {
                            var newHash = _passwordHasher.HashPassword(login.Password);
                            _ = _loginRepository.UpdateAdminPasswordAsync(adminUser.Id, newHash);
                        }

                        var displayName = string.IsNullOrWhiteSpace(adminUser.FirstName)
                            ? (adminUser.UserName ?? "Administrator")
                            : $"{adminUser.FirstName} {adminUser.LastName}".Trim();

                        session.Remove("FailedLoginAttempts");
                        await SignInUserAsync(adminUser.Email ?? login.Email, displayName, "Admin", adminUser.Id.ToString());
                        await PopulateSessionDataAsync("Admin", displayName, 0);
                        return RedirectToAction("Index", "Home");
                    }
                }
            }
            // Role 2 = Teacher
            else if (login.Role == 2)
            {
                var teacher = await _loginRepository.GetTeacherByNameAsync(login.Email);
                bool isValid = false;
                if (teacher != null && !string.IsNullOrEmpty(teacher.Password))
                {
                    isValid = _passwordHasher.VerifyPassword(login.Password, teacher.Password, out bool needsRehash);
                    if (isValid && needsRehash)
                    {
                        var newHash = _passwordHasher.HashPassword(login.Password);
                        _ = _loginRepository.UpdateTeacherPasswordAsync(teacher.TeacherId, newHash);
                    }
                }

                if (!isValid)
                {
                    isValid = await _loginRepository.TeacherLoginAsync(login) == 1;
                    if (isValid && teacher == null)
                    {
                        teacher = await _loginRepository.GetTeacherByNameAsync(login.Email);
                    }
                }

                if (isValid && teacher != null)
                {
                    session.Remove("FailedLoginAttempts");
                    await SignInUserAsync(teacher.Email, teacher.Name, "Teacher", teacher.TeacherId.ToString());
                    await PopulateSessionDataAsync("Teacher", teacher.Name, teacher.TeacherId, teacher.Image);
                    return RedirectToAction("Index", "Home");
                }
            }
            // Role 3 = Student
            else if (login.Role == 3)
            {
                var student = await _loginRepository.GetStudentByEmailAsync(login.Email);
                bool isValid = false;
                if (student != null && !string.IsNullOrEmpty(student.Password))
                {
                    isValid = _passwordHasher.VerifyPassword(login.Password, student.Password, out bool needsRehash);
                    if (isValid && needsRehash)
                    {
                        var newHash = _passwordHasher.HashPassword(login.Password);
                        _ = _loginRepository.UpdateStudentPasswordAsync(student.StudentId, newHash);
                    }
                }

                if (!isValid)
                {
                    isValid = await _loginRepository.TeacherLoginAsync(login) == 1;
                    if (isValid && student == null)
                    {
                        student = await _loginRepository.GetStudentByEmailAsync(login.Email);
                    }
                }

                if (isValid && student != null)
                {
                    session.Remove("FailedLoginAttempts");
                    await SignInUserAsync(student.Email, student.Name, "Student", student.StudentId.ToString());
                    await PopulateSessionDataAsync("Student", student.Name, student.StudentId, student.Image);
                    return RedirectToAction("Index", "Home");
                }
            }

            // Authentication failed
            failedAttempts++;
            session.SetInt32("FailedLoginAttempts", failedAttempts);
            _logger.LogWarning("Failed login attempt {Count} for {Email} with role {Role}", failedAttempts, login.Email, login.Role);

            TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
            TempData["Messages"] = "Invalid UserId or Password.";
            return View(login);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword(bool reset = false)
        {
            if (reset || !HasSession())
            {
                ClearForgotPasswordSession();
                return View(new ForgotPasswordViewModel { Step = ForgotPasswordStep.VerifyEmail });
            }

            var session = HttpContext.Session;
            var sessionEmail = session.GetString(SessionForgotEmail);
            var sessionOtp = session.GetString(SessionForgotOtp);
            var expiryStr = session.GetString(SessionForgotExpiry);
            var isVerified = session.GetString(SessionForgotVerified);

            if (string.IsNullOrWhiteSpace(sessionEmail) ||
                string.IsNullOrWhiteSpace(sessionOtp) ||
                !long.TryParse(expiryStr, out long expiryTicks) ||
                DateTime.UtcNow.Ticks > expiryTicks)
            {
                ClearForgotPasswordSession();
                return View(new ForgotPasswordViewModel { Step = ForgotPasswordStep.VerifyEmail });
            }

            if (string.Equals(isVerified, "true", StringComparison.Ordinal))
            {
                return View(new ForgotPasswordViewModel
                {
                    Step = ForgotPasswordStep.ResetPassword,
                    Email = sessionEmail
                });
            }

            bool justSent = string.Equals(session.GetString(SessionForgotJustSent), "true", StringComparison.Ordinal);
            session.Remove(SessionForgotJustSent);

            int remainingSeconds = Math.Max(
                0,
                (int)Math.Ceiling((new DateTime(expiryTicks, DateTimeKind.Utc) - DateTime.UtcNow).TotalSeconds));

            return View(new ForgotPasswordViewModel
            {
                Step = ForgotPasswordStep.VerifyOtp,
                Email = sessionEmail,
                OtpRemainingSeconds = remainingSeconds,
                HideResendButton = justSent && remainingSeconds > 0
            });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendOtp(ForgotPasswordViewModel model)
        {
            model.Step = ForgotPasswordStep.VerifyEmail;
            model.Email = model.Email?.Trim() ?? string.Empty;

            if (!ModelState.IsValid)
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Please enter a valid email address.";
                return View("ForgotPassword", model);
            }

            var (adminUser, teacher, student) = await FindAccountsByEmailAsync(model.Email);
            bool hasAccount = adminUser != null || teacher != null || student != null;

            if (!hasAccount)
            {
                var configuredAdminEmail = _configuration["AdminUser:Email"] ?? "Admin@gmail.com";
                var errorMessage = string.Equals(model.Email, configuredAdminEmail, StringComparison.OrdinalIgnoreCase)
                    ? "This administrator account is configured via application settings and cannot be reset here."
                    : "No active account found with that email address.";

                ModelState.AddModelError(nameof(model.Email), errorMessage);
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = errorMessage;
                return View("ForgotPassword", model);
            }

            if (!HasSession())
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Session is required for OTP verification.";
                return View("ForgotPassword", model);
            }

            string otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
            long expiryTicks = DateTime.UtcNow.AddMinutes(5).Ticks;

            var session = HttpContext.Session;
            session.SetString(SessionForgotEmail, model.Email);
            session.SetString(SessionForgotOtp, otp);
            session.SetString(SessionForgotExpiry, expiryTicks.ToString());
            session.SetInt32(SessionForgotAttempts, 0);
            session.SetString(SessionForgotVerified, "false");
            session.SetString(SessionForgotJustSent, "true");

            var emailResult = _emailService != null
                ? await _emailService.SendOtpEmailAsync(model.Email, otp)
                : new EmailSendResult(false, SentViaSmtp: false, ErrorMessage: "Email service is not configured.");

            if (!emailResult.Success)
            {
                ClearForgotPasswordSession();
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = emailResult.ErrorMessage ?? "Failed to send OTP email.";
                return View("ForgotPassword", model);
            }

            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = emailResult.SentViaSmtp
                ? $"OTP has been sent to {model.Email}. Please enter the 6-digit OTP below."
                : $"OTP generated for {model.Email}. (SMTP not configured — Development OTP: {otp})";

            return RedirectToAction(nameof(ForgotPassword));
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult VerifyOtp(ForgotPasswordViewModel model)
        {
            model.Step = ForgotPasswordStep.VerifyOtp;
            model.Otp = model.Otp?.Trim();

            if (!HasSession())
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Session is required for OTP verification.";
                return View("ForgotPassword", new ForgotPasswordViewModel { Step = ForgotPasswordStep.VerifyEmail });
            }

            var session = HttpContext.Session;
            var sessionEmail = session.GetString(SessionForgotEmail);
            var sessionOtp = session.GetString(SessionForgotOtp);
            var expiryStr = session.GetString(SessionForgotExpiry);
            int attempts = session.GetInt32(SessionForgotAttempts) ?? 0;

            if (string.IsNullOrWhiteSpace(sessionEmail) ||
                string.IsNullOrWhiteSpace(sessionOtp) ||
                !long.TryParse(expiryStr, out long expiryTicks) ||
                DateTime.UtcNow.Ticks > expiryTicks)
            {
                ClearForgotPasswordSession();
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Your OTP has expired. Please enter your email to request a new OTP.";
                return View("ForgotPassword", new ForgotPasswordViewModel
                {
                    Step = ForgotPasswordStep.VerifyEmail,
                    Email = model.Email
                });
            }

            model.Email = sessionEmail;
            model.OtpRemainingSeconds = Math.Max(
                0,
                (int)Math.Ceiling((new DateTime(expiryTicks, DateTimeKind.Utc) - DateTime.UtcNow).TotalSeconds));
            model.HideResendButton = model.OtpRemainingSeconds > 0;

            if (!ModelState.IsValid)
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Please enter the 6-digit OTP.";
                return View("ForgotPassword", model);
            }

            bool isMatch = model.Otp!.Length == sessionOtp.Length &&
                           CryptographicOperations.FixedTimeEquals(
                               Encoding.UTF8.GetBytes(model.Otp),
                               Encoding.UTF8.GetBytes(sessionOtp));

            if (!isMatch)
            {
                attempts++;
                session.SetInt32(SessionForgotAttempts, attempts);

                if (attempts >= 5)
                {
                    ClearForgotPasswordSession();
                    TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                    TempData["Messages"] = "Too many invalid OTP attempts. Please request a new OTP.";
                    return View("ForgotPassword", new ForgotPasswordViewModel
                    {
                        Step = ForgotPasswordStep.VerifyEmail,
                        Email = sessionEmail
                    });
                }

                ModelState.AddModelError(nameof(model.Otp), "Invalid OTP. Please check your email and try again.");
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Invalid OTP. Please check your email and try again.";
                return View("ForgotPassword", model);
            }

            session.SetString(SessionForgotVerified, "true");
            ModelState.Clear();
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = "OTP verified successfully. Please enter your new password.";
            return View("ForgotPassword", new ForgotPasswordViewModel
            {
                Step = ForgotPasswordStep.ResetPassword,
                Email = sessionEmail
            });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ForgotPasswordViewModel model)
        {
            model.Step = ForgotPasswordStep.ResetPassword;
            model.NewPassword = model.NewPassword?.Trim();
            model.ConfirmPassword = model.ConfirmPassword?.Trim();

            if (!HasSession())
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Session is required to reset password.";
                return View("ForgotPassword", new ForgotPasswordViewModel { Step = ForgotPasswordStep.VerifyEmail });
            }

            var session = HttpContext.Session;
            var sessionEmail = session.GetString(SessionForgotEmail);
            var isVerified = session.GetString(SessionForgotVerified);
            var expiryStr = session.GetString(SessionForgotExpiry);

            if (string.IsNullOrWhiteSpace(sessionEmail) ||
                !string.Equals(isVerified, "true", StringComparison.Ordinal) ||
                !long.TryParse(expiryStr, out long expiryTicks) ||
                DateTime.UtcNow.Ticks > expiryTicks)
            {
                ClearForgotPasswordSession();
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "OTP verification expired or incomplete. Please verify your email again.";
                return View("ForgotPassword", new ForgotPasswordViewModel { Step = ForgotPasswordStep.VerifyEmail });
            }

            model.Email = sessionEmail;
            ModelState.Remove(nameof(model.Email));

            if (!ModelState.IsValid)
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Please correct the password validation errors.";
                return View("ForgotPassword", model);
            }

            var (adminUser, teacher, student) = await FindAccountsByEmailAsync(sessionEmail);
            string passwordHash = _passwordHasher.HashPassword(model.NewPassword!);
            bool updated = false;

            if (adminUser != null)
            {
                updated |= await _loginRepository.UpdateAdminPasswordAsync(adminUser.Id, passwordHash);
            }

            if (teacher != null)
            {
                updated |= await _loginRepository.UpdateTeacherPasswordAsync(teacher.TeacherId, passwordHash);
            }

            if (student != null)
            {
                updated |= await _loginRepository.UpdateStudentPasswordAsync(student.StudentId, passwordHash);
            }

            if (!updated)
            {
                TempData["MessageCode"] = MessageCodeEnum.Error.GetHashCode();
                TempData["Messages"] = "Unable to update password. Please try again.";
                return View("ForgotPassword", model);
            }

            ClearForgotPasswordSession();
            session.Remove("FailedLoginAttempts");
            _logger.LogInformation("Password changed via OTP verification for {Email}", sessionEmail);
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = "Password changed successfully. Please login with your new password.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<(AdminUserDbRecord? Admin, Teacher? Teacher, Student? Student)> FindAccountsByEmailAsync(string email)
        {
            var adminTask = _loginRepository.GetAdminByEmailAsync(email);
            var teacherTask = _loginRepository.GetTeacherByNameAsync(email);
            var studentTask = _loginRepository.GetStudentByEmailAsync(email);

            await Task.WhenAll(adminTask, teacherTask, studentTask);

            var admin = adminTask.Result;
            var teacher = teacherTask.Result is { IsDelete: false } activeTeacher ? activeTeacher : null;
            var student = studentTask.Result is { IsDelete: false } activeStudent ? activeStudent : null;

            return (admin, teacher, student);
        }

        private bool HasSession() => HttpContext?.Features?.Get<ISessionFeature>() != null;

        private void ClearForgotPasswordSession()
        {
            if (!HasSession()) return;

            var session = HttpContext.Session;
            session.Remove(SessionForgotEmail);
            session.Remove(SessionForgotOtp);
            session.Remove(SessionForgotExpiry);
            session.Remove(SessionForgotAttempts);
            session.Remove(SessionForgotVerified);
            session.Remove(SessionForgotJustSent);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            _logger.LogInformation("User logged out successfully.");
            return RedirectToAction("Index", "Login");
        }

        [HttpGet]
        public async Task<IActionResult> SignOutGet()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }

        private async Task SignInUserAsync(string email, string name, string role, string? id)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, id ?? email),
                new(ClaimTypes.Name, name),
                new(ClaimTypes.Email, email),
                new(ClaimTypes.Role, role),
                new("RoleType", role)
            };

            if (!string.IsNullOrEmpty(id))
            {
                claims.Add(new Claim("EntityId", id));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);
        }

        private async Task PopulateSessionDataAsync(string roleType, string userName, int entityId, string? image = null)
        {
            var session = HttpContext.Session;
            session.Clear();

            session.SetString("RoleType", roleType);
            session.SetString("UserId", userName);
            session.SetString("Image", string.IsNullOrWhiteSpace(image) ? roleType : image);
            session.SetInt32("TeacharId", entityId); // Kept for backward compatibility with legacy views
            session.SetInt32("TeacherId", entityId);
            session.SetInt32("TotalStudent", 0);
            session.SetInt32("TotalNewStudent", 0);
            session.SetInt32("PresentTeacher", 0);
            session.SetInt32("AbsentTeacher", 0);

            // Populate dashboard counts asynchronously only upon successful login
            try
            {
                var totalStudents = await _studentRepository.GetStudentNameAsync();
                var newStudents = await _studentRepository.GetTotalNewStudentAsync();
                var presentTeachers = await _teacherAttendenceRepository.GetPresentTeachersAsync();
                var absentTeachers = await _teacherAttendenceRepository.GetAbsentTeachersAsync();

                session.SetInt32("TotalStudent", totalStudents?.Count ?? 0);
                session.SetInt32("TotalNewStudent", newStudents?.Count ?? 0);
                session.SetInt32("PresentTeacher", presentTeachers?.Count ?? 0);
                session.SetInt32("AbsentTeacher", absentTeachers?.Count ?? 0);

                int roleId = roleType == "Admin" ? 1 : (roleType == "Teacher" ? 2 : 3);
                var roleManagement = _roleManagementRepository.GetRoleManagementListByRoleType(roleId);
                if (roleManagement?.RoleDetails != null)
                {
                    foreach (var item in roleManagement.RoleDetails)
                    {
                        session.SetInt32(item.ScreenId.ToString(), item.Hide ? 1 : 0);
                        session.SetObject("Screen" + item.ScreenId, item);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not populate all optional dashboard stats into session.");
            }
        }
    }
}
