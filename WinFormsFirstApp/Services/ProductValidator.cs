using WinFormsFirstApp.Models;

namespace WinFormsFirstApp.Services
{
    public static class ProductValidator
    {
        public static List<ValidationError> Validate(Product candidate)
        {
            var errors = new List<ValidationError>();

            if (string.IsNullOrWhiteSpace(candidate.Name))
            {
                errors.Add(new ValidationError(nameof(candidate.Name), "Name is required."));
            }

            if (string.IsNullOrWhiteSpace(candidate.Type))
            {
                errors.Add(new ValidationError(nameof(candidate.Type), "Type is required."));
            }

            if (candidate.Quantity <= 0)
            {
                errors.Add(new ValidationError(nameof(candidate.Quantity), "Quantity must be greater than 0."));
            }

            return errors;
        }
    }
}

