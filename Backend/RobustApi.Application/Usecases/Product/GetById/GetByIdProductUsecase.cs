using RobustApi.Application.DTOs.Product.Add;
using RobustApi.Application.Exceptions.Product;
using RobustApi.Application.Mapping;
using RobustApi.Domain.Interfaces.Repositories;

namespace RobustApi.Application.Usecases.Product.GetById
{
    public class GetByIdProductUsecase(IProductsRepository repository)
    {
        private readonly IProductsRepository _repository = repository;


        public async Task<AddProductResponse> Execute(int id, CancellationToken ct)
        {
           var product = await _repository.GetByIdAsync(id, ct);
            return product == null ? throw new NotFoundException() : ProductMapping.ProductToResponse(product);
        }

    }

}
