using FluentValidation;
using Warehouse.API.DTOs;

namespace Warehouse.API.Validators
{
    public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
    {
        public CreateProductRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Името е задължително!");
            RuleFor(x => x.Price).GreaterThan(0).WithMessage("Цената трябва да е положителна!");
            RuleFor(x => x.Quantity).GreaterThanOrEqualTo(0);
        }
    }
}