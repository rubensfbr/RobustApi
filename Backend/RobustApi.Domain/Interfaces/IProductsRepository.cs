using RobustApi.Domain.Entities;

namespace RobustApi.Domain.Interfaces
{
    public interface IProductsRepository
    {
        Task AddProduct(Product product , CancellationToken ct);
    }
}
