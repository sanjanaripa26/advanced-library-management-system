using ALMS.Web.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Xunit;

namespace ALMS.Tests.Authentication
{
    public class PasswordHashingTests
    {
        private readonly PasswordHasher<ApplicationUser> _hasher = new();

        [Fact]
        public void Password_ShouldBeHashed()
        {
            var user = new ApplicationUser();

            string password = "TestPassword123!";

            string hash = _hasher.HashPassword(user, password);

            Assert.NotNull(hash);
            Assert.NotEqual(password, hash);
        }

        [Fact]
        public void CorrectPassword_ShouldBeVerified()
        {
            var user = new ApplicationUser();

            string password = "TestPassword123!";

            string hash = _hasher.HashPassword(user, password);

            var result = _hasher.VerifyHashedPassword(
                user, hash, password);

            Assert.NotEqual(
                PasswordVerificationResult.Failed, result);
        }

        [Fact]
        public void IncorrectPassword_ShouldBeRejected()
        {
            var user = new ApplicationUser();

            string hash = _hasher.HashPassword(
                user, "TestPassword123!");

            var result = _hasher.VerifyHashedPassword(
                user, hash, "WrongPassword123!");

            Assert.Equal(
                PasswordVerificationResult.Failed, result);
        }

        [Fact]
        public void SamePassword_ShouldGenerateDifferentHashes()
        {
            var user = new ApplicationUser();

            string password = "TestPassword123!";

            string hash1 = _hasher.HashPassword(user, password);
            string hash2 = _hasher.HashPassword(user, password);

            Assert.NotEqual(hash1, hash2);
        }
    }
}