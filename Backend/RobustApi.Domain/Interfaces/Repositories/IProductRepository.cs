using RobustApi.Domain.Entities;

namespace RobustApi.Domain.Interfaces.Repositories
{
    public interface IProductRepository
    {
        Task AddProduct(Product product , CancellationToken ct);

        Task<IEnumerable<Product>> GetAllProduct(int skip, int take, CancellationToken ct);

        Task<Product?> GetByIdAsync(int id, CancellationToken ct);

        Task<Product?> GetById(int id, CancellationToken ct);

        Task DeleteAsync(int id, CancellationToken ct);

        Task Update(Product product, CancellationToken ct);

        Task<int> CountAsync(CancellationToken ct);
    }
}
