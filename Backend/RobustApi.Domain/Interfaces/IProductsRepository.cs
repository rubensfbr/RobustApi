using RobustApi.Domain.Entities;

namespace RobustApi.Domain.Interfaces
{
    public interface IProductsRepository
    {
        Task AddProduct(Product product , CancellationToken ct);

        Task<IEnumerable<Product>> GetAllProduct(int skip, int take, CancellationToken ct);

        Task<Product?> GetByIdAsync(Guid id, CancellationToken ct);
    }
}
