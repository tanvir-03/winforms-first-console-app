using FluentValidation;
using WinFormsFirstApp.Models;

namespace WinFormsFirstApp.Services
{
    public class CustomerValidator : AbstractValidator<Customer>
    {
        public CustomerValidator()
        {
            RuleFor(c => c.Name)
                .NotEmpty().WithMessage("Name is required.")
                .Length(2, 100).WithMessage("Name must be between 2 and 100 characters.");

            RuleFor(c => c.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email address is required.");

            RuleFor(c => c.Address)
                .NotEmpty().WithMessage("Address is required.");

            RuleFor(c => c.DialCode)
                .NotEmpty().WithMessage("Dial code is required.");

            RuleFor(c => c.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^\d{7,15}$").WithMessage("Phone number must be between 7 and 15 digits.");
        }
    }
}
