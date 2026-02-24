using Microsoft.EntityFrameworkCore;
using RobustApi.Application.DTOs.Product.Add;
using RobustApi.Application.Mapping;
using RobustApi.Domain.Entities;
using RobustApi.Domain.Interfaces;
using RobustApi.Infrastructure.Data;

namespace RobustApi.Infrastructure.Repositories
{
    public class ProductRepository(AppDbContext context) : IProductsRepository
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

        public async Task<Product> GetByIdAsync(Guid id, CancellationToken ct)
        {
            return await _context.Products
                 .AsNoTracking()
                 .Where(p => p.Id.Equals(id))
                 .Select(ProductMapping.ProductToResponse)
                 .FirstOrDefault();
                
                 
                 ;

            // await _context.Products.AsNoTracking().Where(x => x.Id == id).Select(UserMapping.ToResponseExpression).FirstOrDefaultAsync();
        }
    }
}
