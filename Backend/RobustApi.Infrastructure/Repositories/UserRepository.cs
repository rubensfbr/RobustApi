using Microsoft.EntityFrameworkCore;
using RobustApi.Domain.Entities;
using RobustApi.Domain.Interfaces.Repositories;
using RobustApi.Infrastructure.Data;

namespace RobustApi.Infrastructure.Repositories
{
    public class UserRepository(AppDbContext context) : IUserRepository
    {
        private readonly AppDbContext _context = context;

        public async Task RegisterUser(User user, CancellationToken ct)
        {
            await _context.User.AddAsync(user, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<User?> GetByEmail(string email, CancellationToken ct)
        {
            // 1. AsNoTracking: Melhora a performance em consultas de leitura pura (read-only)
            // 2. FirstOrDefaultAsync: Busca o primeiro registro que bate com o e-mail
            // 3. CancellationToken: Permite cancelar a busca se o usuário desistir da requisição
            return await _context.User
               .AsNoTracking()
              // .AnyAsync(u => u.Email == email, ct);
              .FirstOrDefaultAsync(u => u.Email.Equals(email), ct);
        }

        public async Task<bool> ExistActiveUserWithEmail(string email, CancellationToken ct)
        {
            return await _context.User
                .AsNoTracking()
                .AnyAsync(u => u.Email == email, ct);
        }

        public async Task<IEnumerable<User>> GetListUsersAsync(int skip, int take, CancellationToken ct)
        {
            return await _context.User
            .AsNoTracking()
            .Skip(skip)
            .Take(take)
            .ToListAsync(ct);
        }

        public async Task<User> GetByIdAsync(Guid id, CancellationToken ct)
        {
            return await _context.User
                .FirstAsync(user => user.Id == id && user.Active, ct);
        }


        public async Task Update(User user, CancellationToken ct)
        {
            _context.User.Update(user);
            await _context.SaveChangesAsync(ct);
        }
    }
}
