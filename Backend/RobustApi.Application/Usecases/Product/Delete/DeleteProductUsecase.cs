
using RobustApi.Application.DTOs.Product.Delete;
using RobustApi.Domain.Interfaces.Repositories;

namespace RobustApi.Application.Usecases.Product.Delete
{
    public class DeleteProductUsecase(IProductRepository repository)
    {
        private readonly IProductRepository _repository = repository;


        public async Task<DeleteProductResponse> Execute(int id, CancellationToken ct)
        {
            var product = await _repository.GetById(id, ct);

            if (product == null)
                return new (false, "Product not found.");

            await _repository.DeleteAsync(id, ct);

            return new(true, "Product successfully deleted.");
        }

    }
}
