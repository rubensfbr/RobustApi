using FluentValidation;
using RobustApi.Application.DTOs.Product.Add;

namespace RobustApi.Application.Validator
{
    public class AddProductValidator : AbstractValidator<AddProductRequest>
    {
        public AddProductValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("O nome é obrigatório.");

            RuleFor(x => x.Price)
                .NotEmpty().WithMessage("O preço é obrigatório.");

            RuleFor(x => x.Quantity)
                .NotEmpty().WithMessage("A quantidade é obrigatória.");
        }
    }

}
