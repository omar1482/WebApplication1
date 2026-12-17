using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace FactoryMonitoringAPI.DTOs.Users
{
    public sealed class PasswordPolicyAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not string password)
            {
                return ValidationResult.Success;
            }

            if (password.Length < 12)
            {
                return new ValidationResult("The password must contain at least 12 characters.");
            }

            if (!Regex.IsMatch(password, "[A-Za-z]") || !Regex.IsMatch(password, "[0-9]"))
            {
                return new ValidationResult("The password must contain at least one letter and one digit.");
            }

            return ValidationResult.Success;
        }
    }
}
