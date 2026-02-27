
using FluentValidation;
using RobustApi.Application.DTOs.Product.Add;
using RobustApi.Application.DTOs.Product.Update;
using RobustApi.Application.Exceptions.User;
using RobustApi.Application.Mapping;
using RobustApi.Domain.Interfaces.Repositories;

namespace RobustApi.Application.Usecases.Product.Update
{
    public class UpdateProductUsecase(IProductRepository repository, IValidator<AddProductRequest> validator)
    {
        private readonly IProductRepository _repository = repository;


        public async Task<UpdateProductResponse> Execute(UpdateProductRequest request, CancellationToken ct)
        {
            await Validate(request, ct);

            var product = await _repository.GetById(request.id, ct);

            if (product == null)
            {
                return new UpdateProductResponse(false, "Product not found.");
            }
            product.Name = request.Name;
            product.Price = request.Price;
            product.Quantity = request.Quantity;

            await _repository.Update(product, ct);

            return new UpdateProductResponse(false, "Atualization success");

        }

        private async Task Validate(UpdateProductRequest request, CancellationToken ct)
        {
            //var result = await _validator.ValidateAsync(request, ct);

            //if (!result.IsValid)
            //{
            //    var errorMessages = result.Errors.Select(e => e.ErrorMessage).ToList();

            //    throw new ErrorOnValidationExceptions(errorMessages);
            //}
        }
    }
}
