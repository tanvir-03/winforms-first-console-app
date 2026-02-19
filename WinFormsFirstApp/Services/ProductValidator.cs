using FluentValidation;
using WinFormsFirstApp.Models;

namespace WinFormsFirstApp.Services
{
    public class ProductValidator : AbstractValidator<Product>
    {
        public ProductValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("Name is required.")
                .Length(2, 100).WithMessage("Name must be between 2 and 100 characters.");

            RuleFor(p => p.Type)
                .NotEmpty().WithMessage("Type is required.")
                .NotEqual("All").WithMessage("Please select a valid type.");

            RuleFor(p => p.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than zero.");
        }
    }
}
