using Microsoft.EntityFrameworkCore;
using RobustApi.Domain.Entities;
using RobustApi.Domain.Interfaces.Repositories;
using RobustApi.Infrastructure.Data;

namespace RobustApi.Infrastructure.Repositories
{
    public class ProductRepository(AppDbContext context) : IProductRepository
    {
        private readonly AppDbContext _context = context;

        public async Task AddProduct(Product product, CancellationToken ct)
        {
            await _context.Products.AddAsync(product, ct);
            await _context.SaveChangesAsync(ct);
        }
        
        public async Task<IEnumerable<Product>> GetAllProduct(int skip, int take, CancellationToken ct)
        {
            return await _context.Products
           .AsNoTracking()
           .Skip(skip)
           .Take(take)
           .ToListAsync(ct);
        }

        public async Task<Product?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.Products
                 .AsNoTracking()
                 .FirstOrDefaultAsync(p => p.Id == id, cancellationToken: ct);
            ;
        }

        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            await _context.Products
                 .Where(p => p.Id == id)
                 .ExecuteDeleteAsync(ct);
        }

        public async Task<Product?> GetById(int id, CancellationToken ct)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        }

        public async Task Update(Product product, CancellationToken ct)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<int> CountAsync(CancellationToken ct)
        {
            return await _context.Products.CountAsync(ct);
        }
    }
}
