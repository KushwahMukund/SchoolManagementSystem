using BCrypt.Net;

namespace SchoolManagementSystem2.Services.Security
{
    public class PasswordHasherService : IPasswordHasherService
    {
        private const int WorkFactor = 11;

        public string HashPassword(string plainPassword)
        {
            if (string.IsNullOrWhiteSpace(plainPassword))
            {
                throw new ArgumentException("Password cannot be null or empty.", nameof(plainPassword));
            }

            return BCrypt.Net.BCrypt.EnhancedHashPassword(plainPassword, WorkFactor);
        }

        public bool VerifyPassword(string plainPassword, string passwordHash, out bool needsRehash)
        {
            needsRehash = false;

            if (string.IsNullOrEmpty(plainPassword) || string.IsNullOrEmpty(passwordHash))
            {
                return false;
            }

            // Check if stored hash is a valid BCrypt hash
            if (passwordHash.StartsWith("$2a$") || passwordHash.StartsWith("$2b$") || passwordHash.StartsWith("$2y$"))
            {
                try
                {
                    bool isValid = BCrypt.Net.BCrypt.EnhancedVerify(plainPassword, passwordHash);
                    return isValid;
                }
                catch
                {
                    return false;
                }
            }

            // Graceful backward-compatibility fallback for legacy unhashed passwords:
            // If the legacy database stored raw plaintext, accept match once and flag for rehash.
            if (string.Equals(plainPassword, passwordHash, StringComparison.Ordinal))
            {
                needsRehash = true;
                return true;
            }

            return false;
        }
    }
}
