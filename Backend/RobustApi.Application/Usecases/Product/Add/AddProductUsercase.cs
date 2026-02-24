using FluentValidation;
using RobustApi.Application.DTOs.Product.Add;
using RobustApi.Application.Exceptions.User;
using RobustApi.Application.Mapping;
using RobustApi.Domain.Interfaces.Repositories;

namespace RobustApi.Application.Usecases.Product.Add
{
    public class AddProductUsercase(IProductsRepository repository, IValidator<AddProductRequest> validator)
    {
        private readonly IProductsRepository _repository = repository;
        private readonly IValidator<AddProductRequest> _validator = validator;

        public async Task<AddProductResponse> Execute(AddProductRequest request, CancellationToken ct)
        {
            await Validate(request, ct);

            var product = ProductMapping.RequestToProduct(request);

            await _repository.AddProduct(product, ct);

            return ProductMapping.ProductToResponse(product);
        }

        private async Task Validate(AddProductRequest request, CancellationToken ct)
        {
            var result = await _validator.ValidateAsync(request, ct);

           if (!result.IsValid)
            {
                var errorMessages = result.Errors.Select(e => e.ErrorMessage).ToList();

                throw new ErrorOnValidationExceptions(errorMessages);
            }
        }
    }

}
