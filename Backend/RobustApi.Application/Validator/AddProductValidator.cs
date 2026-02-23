using FluentValidation;
using RobustApi.Application.DTOs.Product.Add;

namespace RobustApi.Application.Validator
{
    public class AddProductValidator : AbstractValidator<AddProductRequest>
    {
        public AddProductValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("O nome é obrigatório.")
                .Length(3, 100).WithMessage("O nome deve ter entre 3 e 100 caracteres.");

            RuleFor(x => x.Price)
                .NotEmpty().WithMessage("O preço é obrigatório.");

            RuleFor(x => x.Quantity)
                .NotEmpty().WithMessage("A quantidade é obrigatória.");
        }
    }

}
