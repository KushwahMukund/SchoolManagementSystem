using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using SchoolManagementSystem2.API.Models;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Email;
using SchoolManagementSystem2.Services.Security;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SchoolManagementSystem2.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ILoginRepository _loginRepository;
        private readonly IRoleManagementRepository _roleManagementRepository;
        private readonly IPasswordHasherService _passwordHasher;
        private readonly IConfiguration _configuration;
        private readonly IEmailService? _emailService;
        private readonly IMemoryCache? _memoryCache;
        private readonly ILogger<AuthController>? _logger;

        public AuthController(
            ILoginRepository loginRepository,
            IRoleManagementRepository roleManagementRepository,
            IPasswordHasherService passwordHasher,
            IConfiguration configuration,
            IEmailService? emailService = null,
            IMemoryCache? memoryCache = null,
            ILogger<AuthController>? logger = null)
        {
            _loginRepository = loginRepository;
            _roleManagementRepository = roleManagementRepository;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
            _emailService = emailService;
            _memoryCache = memoryCache;
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var email = request.Email.Trim();
            var password = request.Password.Trim();

            AuthUserDto? authenticatedUser = null;

            if (request.Role == (int)LoginRoleEnum.Admin)
            {
                authenticatedUser = await AuthenticateAdminAsync(email, password);
            }
            else if (request.Role == (int)LoginRoleEnum.Teacher)
            {
                authenticatedUser = await AuthenticateTeacherAsync(email, password);
            }
            else if (request.Role == (int)LoginRoleEnum.Student)
            {
                authenticatedUser = await AuthenticateStudentAsync(email, password);
            }

            if (authenticatedUser == null)
            {
                return Unauthorized(new { Message = "Invalid email, password, or role." });
            }

            if (request.Role != (int)LoginRoleEnum.Admin)
            {
                try
                {
                    var roleData = await _roleManagementRepository.GetRoleManagementListByRoleTypeAsync(request.Role);
                    authenticatedUser.Permissions = roleData?.RoleDetails ?? new List<RoleDetail>();
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "Failed to load role permissions for role {Role}", request.Role);
                }
            }

            var (token, expiresAt) = GenerateJwtToken(authenticatedUser);
            return Ok(new LoginResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = authenticatedUser
            });
        }

        [Authorize]
        [HttpGet("me")]
        [ProducesResponseType(typeof(AuthUserDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCurrentUser()
        {
            var role = User.FindFirstValue("RoleType") ?? User.FindFirstValue(ClaimTypes.Role) ?? "User";
            var email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
            var name = User.Identity?.Name ?? role;
            int.TryParse(User.FindFirstValue("EntityId"), out int entityId);

            var permissions = new List<RoleDetail>();
            int roleTypeId = role.Equals("Teacher", StringComparison.OrdinalIgnoreCase)
                ? (int)LoginRoleEnum.Teacher
                : role.Equals("Student", StringComparison.OrdinalIgnoreCase)
                    ? (int)LoginRoleEnum.Student
                    : 0;

            if (roleTypeId > 0)
            {
                try
                {
                    var roleData = await _roleManagementRepository.GetRoleManagementListByRoleTypeAsync(roleTypeId);
                    permissions = roleData?.RoleDetails ?? new List<RoleDetail>();
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "Failed to load role permissions for {Role}", role);
                }
            }

            return Ok(new AuthUserDto
            {
                EntityId = entityId,
                Name = name,
                Email = email,
                Role = role,
                Permissions = permissions
            });
        }

        [AllowAnonymous]
        [HttpPost("forgot-password/send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] SendOtpRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var email = request.Email.Trim();
            var (adminUser, teacher, student) = await FindAccountsByEmailAsync(email);
            if (adminUser == null && teacher == null && student == null)
            {
                var configuredAdminEmail = _configuration["AdminUser:Email"] ?? "Admin@gmail.com";
                var errorMessage = string.Equals(email, configuredAdminEmail, StringComparison.OrdinalIgnoreCase)
                    ? "This administrator account is configured via application settings and cannot be reset here."
                    : "No active account found with that email address.";
                return NotFound(new { Message = errorMessage });
            }

            if (_memoryCache == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "OTP challenge cache is not configured." });
            }

            string otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
            string challengeToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
            var state = new OtpChallengeState
            {
                Email = email,
                Otp = otp,
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(5),
                Attempts = 0,
                IsVerified = false
            };

            _memoryCache.Set(GetChallengeCacheKey(challengeToken), state, TimeSpan.FromMinutes(10));

            var emailResult = _emailService != null
                ? await _emailService.SendOtpEmailAsync(email, otp)
                : new EmailSendResult(false, SentViaSmtp: false, ErrorMessage: "Email service is not configured.");

            if (!emailResult.Success)
            {
                _memoryCache.Remove(GetChallengeCacheKey(challengeToken));
                return StatusCode(StatusCodes.Status502BadGateway, new { Message = emailResult.ErrorMessage ?? "Failed to send OTP email." });
            }

            return Ok(new
            {
                ChallengeToken = challengeToken,
                ExpiresInSeconds = 300,
                Message = emailResult.SentViaSmtp
                    ? $"OTP has been sent to {email}."
                    : $"OTP generated for {email}. (SMTP not configured — Development OTP: {otp})"
            });
        }

        [AllowAnonymous]
        [HttpPost("forgot-password/verify-otp")]
        public IActionResult VerifyOtp([FromBody] VerifyOtpRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (_memoryCache == null ||
                !_memoryCache.TryGetValue(GetChallengeCacheKey(request.ChallengeToken), out OtpChallengeState? state) ||
                state == null ||
                !string.Equals(state.Email, request.Email.Trim(), StringComparison.OrdinalIgnoreCase) ||
                DateTime.UtcNow > state.ExpiresAtUtc)
            {
                return BadRequest(new { Message = "OTP has expired or is invalid. Please request a new OTP." });
            }

            var submittedOtp = request.Otp.Trim();
            bool isMatch = submittedOtp.Length == state.Otp.Length &&
                           CryptographicOperations.FixedTimeEquals(
                               Encoding.UTF8.GetBytes(submittedOtp),
                               Encoding.UTF8.GetBytes(state.Otp));

            if (!isMatch)
            {
                state.Attempts++;
                if (state.Attempts >= 5)
                {
                    _memoryCache.Remove(GetChallengeCacheKey(request.ChallengeToken));
                    return BadRequest(new { Message = "Too many invalid OTP attempts. Please request a new OTP." });
                }

                return BadRequest(new { Message = "Invalid OTP. Please check your email and try again." });
            }

            string resetToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
            state.IsVerified = true;
            state.ResetToken = resetToken;
            _memoryCache.Set(GetResetCacheKey(resetToken), state, TimeSpan.FromMinutes(10));
            _memoryCache.Remove(GetChallengeCacheKey(request.ChallengeToken));

            return Ok(new
            {
                ResetToken = resetToken,
                Message = "OTP verified successfully."
            });
        }

        [AllowAnonymous]
        [HttpPost("forgot-password/reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (_memoryCache == null ||
                !_memoryCache.TryGetValue(GetResetCacheKey(request.ResetToken), out OtpChallengeState? state) ||
                state == null ||
                !state.IsVerified ||
                !string.Equals(state.Email, request.Email.Trim(), StringComparison.OrdinalIgnoreCase) ||
                DateTime.UtcNow > state.ExpiresAtUtc)
            {
                return BadRequest(new { Message = "Password reset token has expired or is invalid." });
            }

            var (adminUser, teacher, student) = await FindAccountsByEmailAsync(state.Email);
            string passwordHash = _passwordHasher.HashPassword(request.NewPassword.Trim());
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
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Unable to update password. Please try again." });
            }

            _memoryCache.Remove(GetResetCacheKey(request.ResetToken));
            return Ok(new { Message = "Your password has been reset successfully." });
        }

        private async Task<AuthUserDto?> AuthenticateAdminAsync(string email, string password)
        {
            var configuredAdminEmail = _configuration["AdminUser:Email"] ?? "Admin@gmail.com";
            var configuredAdminPassword = _configuration["AdminUser:Password"] ?? "Admin123";

            bool isConfiguredAdminMatch = string.Equals(email, configuredAdminEmail, StringComparison.OrdinalIgnoreCase) &&
                                          (password == configuredAdminPassword || _passwordHasher.VerifyPassword(password, configuredAdminPassword, out _));

            if (isConfiguredAdminMatch)
            {
                return new AuthUserDto
                {
                    EntityId = 0,
                    Name = "Administrator",
                    Email = email,
                    Role = "Admin",
                    Image = "Admin.png"
                };
            }

            var adminUser = await _loginRepository.GetAdminByEmailAsync(email);
            if (adminUser != null && !string.IsNullOrEmpty(adminUser.Password) &&
                _passwordHasher.VerifyPassword(password, adminUser.Password, out bool needsRehash))
            {
                if (needsRehash)
                {
                    _ = _loginRepository.UpdateAdminPasswordAsync(adminUser.Id, _passwordHasher.HashPassword(password));
                }

                var displayName = string.IsNullOrWhiteSpace(adminUser.FirstName)
                    ? (adminUser.UserName ?? "Administrator")
                    : $"{adminUser.FirstName} {adminUser.LastName}".Trim();

                return new AuthUserDto
                {
                    EntityId = adminUser.Id,
                    Name = displayName,
                    Email = adminUser.Email ?? email,
                    Role = "Admin",
                    Image = "Admin.png"
                };
            }

            return null;
        }

        private async Task<AuthUserDto?> AuthenticateTeacherAsync(string email, string password)
        {
            var teacher = await _loginRepository.GetTeacherByNameAsync(email);
            bool isValid = false;

            if (teacher != null && !string.IsNullOrEmpty(teacher.Password))
            {
                isValid = _passwordHasher.VerifyPassword(password, teacher.Password, out bool needsRehash);
                if (isValid && needsRehash)
                {
                    _ = _loginRepository.UpdateTeacherPasswordAsync(teacher.TeacherId, _passwordHasher.HashPassword(password));
                }
            }

            if (!isValid)
            {
                var loginModel = new Login { Email = email, Password = password, Role = (int)LoginRoleEnum.Teacher };
                isValid = await _loginRepository.TeacherLoginAsync(loginModel) == 1;
                if (isValid && teacher == null)
                {
                    teacher = await _loginRepository.GetTeacherByNameAsync(email);
                }
            }

            if (isValid && teacher != null)
            {
                return new AuthUserDto
                {
                    EntityId = teacher.TeacherId,
                    Name = teacher.Name,
                    Email = teacher.Email,
                    Role = "Teacher",
                    Image = teacher.Image
                };
            }

            return null;
        }

        private async Task<AuthUserDto?> AuthenticateStudentAsync(string email, string password)
        {
            var student = await _loginRepository.GetStudentByEmailAsync(email);
            bool isValid = false;

            if (student != null && !string.IsNullOrEmpty(student.Password))
            {
                isValid = _passwordHasher.VerifyPassword(password, student.Password, out bool needsRehash);
                if (isValid && needsRehash)
                {
                    _ = _loginRepository.UpdateStudentPasswordAsync(student.StudentId, _passwordHasher.HashPassword(password));
                }
            }

            if (!isValid)
            {
                var loginModel = new Login { Email = email, Password = password, Role = (int)LoginRoleEnum.Student };
                isValid = await _loginRepository.TeacherLoginAsync(loginModel) == 1;
                if (isValid && student == null)
                {
                    student = await _loginRepository.GetStudentByEmailAsync(email);
                }
            }

            if (isValid && student != null)
            {
                return new AuthUserDto
                {
                    EntityId = student.StudentId,
                    Name = student.Name,
                    Email = student.Email,
                    Role = "Student",
                    Image = student.Image
                };
            }

            return null;
        }

        private async Task<(AdminUserDbRecord? Admin, Teacher? Teacher, Student? Student)> FindAccountsByEmailAsync(string email)
        {
            AdminUserDbRecord? admin = null;
            Teacher? teacher = null;
            Student? student = null;

            try { admin = await _loginRepository.GetAdminByEmailAsync(email); } catch { }
            try { teacher = await _loginRepository.GetTeacherByNameAsync(email); } catch { }
            try { student = await _loginRepository.GetStudentByEmailAsync(email); } catch { }

            return (admin, teacher, student);
        }

        private (string Token, DateTime ExpiresAt) GenerateJwtToken(AuthUserDto user)
        {
            var jwtKey = _configuration["JwtSettings:Key"]
                ?? "SchoolManagementSystem2_ReactApi_JwtSecretKey_2026_ChangeInProduction!";
            var issuer = _configuration["JwtSettings:Issuer"] ?? "SchoolManagementSystem2.API";
            var audience = _configuration["JwtSettings:Audience"] ?? "SchoolManagementSystem2.ReactClient";
            int expirationMinutes = int.TryParse(_configuration["JwtSettings:ExpirationMinutes"], out int parsed) && parsed > 0
                ? parsed
                : 480;

            var expiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes);
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.Name),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, user.Role),
                new("RoleType", user.Role),
                new("EntityId", user.EntityId.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: creds);

            return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
        }

        private static string GetChallengeCacheKey(string token) => $"ApiOtpChallenge:{token}";
        private static string GetResetCacheKey(string token) => $"ApiOtpReset:{token}";

        private sealed class OtpChallengeState
        {
            public string Email { get; set; } = string.Empty;
            public string Otp { get; set; } = string.Empty;
            public DateTime ExpiresAtUtc { get; set; }
            public int Attempts { get; set; }
            public bool IsVerified { get; set; }
            public string? ResetToken { get; set; }
        }
    }
}
