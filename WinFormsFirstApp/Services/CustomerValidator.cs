using System.Text.RegularExpressions;
using WinFormsFirstApp.Models;

namespace WinFormsFirstApp.Services
{
    public static class CustomerValidator
    {
        private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex PhoneRegex = new(@"^\d{7,15}$", RegexOptions.Compiled);

        public static List<ValidationError> Validate(Customer candidate)
        {
            var errors = new List<ValidationError>();

            if (string.IsNullOrWhiteSpace(candidate.Name))
            {
                errors.Add(new ValidationError(nameof(candidate.Name), "Name is required."));
            }

            if (string.IsNullOrWhiteSpace(candidate.Email) || !EmailRegex.IsMatch(candidate.Email))
            {
                errors.Add(new ValidationError(nameof(candidate.Email), "Valid email is required."));
            }

            if (string.IsNullOrWhiteSpace(candidate.Address))
            {
                errors.Add(new ValidationError(nameof(candidate.Address), "Address is required."));
            }

            if (string.IsNullOrWhiteSpace(candidate.DialCode))
            {
                errors.Add(new ValidationError(nameof(candidate.DialCode), "Dial code is required."));
            }

            if (string.IsNullOrWhiteSpace(candidate.PhoneNumber) || !PhoneRegex.IsMatch(candidate.PhoneNumber))
            {
                errors.Add(new ValidationError(nameof(candidate.PhoneNumber), "Phone number must be 7-15 digits."));
            }

            return errors;
        }
    }
}

