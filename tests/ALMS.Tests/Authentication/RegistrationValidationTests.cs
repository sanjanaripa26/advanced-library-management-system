using ALMS.Web.ViewModels.Account;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace ALMS.Tests.Authentication
{
    public class RegistrationValidationTests
    {
        [Fact]
        public void Registration_WithDifferentPasswords_ShouldFail()
        {
            var model = new RegisterViewModel
            {
                FullName = "Test Member",
                Email = "test@example.com",
                PhoneNumber = "01712345678",
                Department = "CSE",
                Password = "TestPassword123!",
                ConfirmPassword = "DifferentPassword123!"
            };

            var context = new ValidationContext(model);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(
                model,
                context,
                results,
                validateAllProperties: true);

            Assert.False(isValid);

            Assert.Contains(results, result =>
                result.ErrorMessage == "Passwords do not match.");
        }
        [Fact]
        public void Registration_WithEmptyFields_ShouldFail()
        {
            var model = new RegisterViewModel();

            var context = new ValidationContext(model);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(
                model,
                context,
                results,
                true);

            Assert.False(isValid);

            Assert.Contains(results, r =>
                r.ErrorMessage == "Full name is required.");

            Assert.Contains(results, r =>
                r.ErrorMessage == "Email is required.");

            Assert.Contains(results, r =>
                r.ErrorMessage == "Password is required.");
        }

        [Fact]
        public void Registration_WithInvalidEmail_ShouldFail()
        {
            var model = new RegisterViewModel
            {
                FullName = "Test Member",
                Email = "invalid-email",
                PhoneNumber = "01712345678",
                Department = "CSE",
                Password = "TestPassword123!",
                ConfirmPassword = "TestPassword123!"
            };

            var context = new ValidationContext(model);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(
                model,
                context,
                results,
                true);

            Assert.False(isValid);

            Assert.Contains(results, r =>
                r.ErrorMessage == "Enter a valid email.");
        }

        [Fact]
        public void Registration_WithValidData_ShouldPass()
        {
            var model = new RegisterViewModel
            {
                FullName = "Test Member",
                Email = "test@example.com",
                PhoneNumber = "01712345678",
                Department = "CSE",
                Address = "Dhaka",
                Password = "TestPassword123!",
                ConfirmPassword = "TestPassword123!"
            };

            var context = new ValidationContext(model);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(
                model,
                context,
                results,
                true);

            Assert.True(isValid);
            Assert.Empty(results);
        }
    }
}