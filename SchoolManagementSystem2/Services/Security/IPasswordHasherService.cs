namespace SchoolManagementSystem2.Services.Security
{
    public interface IPasswordHasherService
    {
        /// <summary>
        /// Hashes a plain-text password using BCrypt with a secure work factor.
        /// </summary>
        string HashPassword(string plainPassword);

        /// <summary>
        /// Verifies a plain-text password against a hashed password or legacy plain-text password.
        /// Returns true if valid, and outputs whether the password should be rehashed.
        /// </summary>
        bool VerifyPassword(string plainPassword, string passwordHash, out bool needsRehash);
    }
}
