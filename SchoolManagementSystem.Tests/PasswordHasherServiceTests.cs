using SchoolManagementSystem2.Services.Security;
using Xunit;

namespace SchoolManagementSystem.Tests
{
    public class PasswordHasherServiceTests
    {
        private readonly IPasswordHasherService _hasher = new PasswordHasherService();

        [Fact]
        public void HashPassword_ShouldProduceValidBCryptHash()
        {
            // Arrange
            string password = "SecretPassword123!";

            // Act
            string hash = _hasher.HashPassword(password);

            // Assert
            Assert.NotNull(hash);
            Assert.StartsWith("$2", hash); // Standard BCrypt prefix
            Assert.True(hash.Length >= 50);
        }

        [Fact]
        public void VerifyPassword_WithCorrectPassword_ReturnsTrue()
        {
            // Arrange
            string password = "MyP@ssword2026";
            string hash = _hasher.HashPassword(password);

            // Act
            bool isValid = _hasher.VerifyPassword(password, hash, out bool needsRehash);

            // Assert
            Assert.True(isValid);
            Assert.False(needsRehash);
        }

        [Fact]
        public void VerifyPassword_WithWrongPassword_ReturnsFalse()
        {
            // Arrange
            string password = "CorrectPassword";
            string hash = _hasher.HashPassword(password);

            // Act
            bool isValid = _hasher.VerifyPassword("WrongPassword", hash, out _);

            // Assert
            Assert.False(isValid);
        }

        [Fact]
        public void VerifyPassword_WithLegacyPlaintext_ReturnsTrueAndFlagsRehash()
        {
            // Arrange
            string plainTextPassword = "OldAdminPassword123";

            // Act: verify against unhashed plain-text legacy record
            bool isValid = _hasher.VerifyPassword(plainTextPassword, plainTextPassword, out bool needsRehash);

            // Assert
            Assert.True(isValid);
            Assert.True(needsRehash, "Legacy plaintext password must be flagged for rehash into BCrypt.");
        }

        [Theory]
        [InlineData("", "someHash")]
        [InlineData("password", "")]
        [InlineData(null, "someHash")]
        [InlineData("password", null)]
        public void VerifyPassword_WithNullOrEmpty_ReturnsFalse(string? pass, string? hash)
        {
            // Act
            bool isValid = _hasher.VerifyPassword(pass!, hash!, out _);

            // Assert
            Assert.False(isValid);
        }

        [Fact]
        public void HashPassword_ProducesUniqueSaltsForSamePassword()
        {
            // Arrange
            string password = "IdenticalPassword";

            // Act
            string hash1 = _hasher.HashPassword(password);
            string hash2 = _hasher.HashPassword(password);

            // Assert: Salt ensures two identical passwords never produce the same hash string
            Assert.NotEqual(hash1, hash2);
            Assert.True(_hasher.VerifyPassword(password, hash1, out _));
            Assert.True(_hasher.VerifyPassword(password, hash2, out _));
        }

        [Fact]
        public void HashPassword_WithEmptyString_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _hasher.HashPassword(""));
        }
    }
}
