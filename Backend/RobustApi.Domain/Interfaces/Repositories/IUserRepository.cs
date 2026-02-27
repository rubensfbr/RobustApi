using RobustApi.Domain.Entities;

namespace RobustApi.Domain.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task RegisterUser(User user, CancellationToken ct);

        Task<User?> GetByEmail(string email, CancellationToken ct);
        
        Task<bool> ExistActiveUserWithEmail(string email, CancellationToken ct);

        Task<IEnumerable<User>> GetListUsersAsync(int skip, int take, CancellationToken ct);

        Task<User> GetByIdAsync(Guid id, CancellationToken ct);

        Task Update(User user, CancellationToken ct);




        //Task<Usuario?> GetByIdAsync(Guid id, CancellationToken ct);
        //Task<User?> GetByEmail(string email, CancellationToken ct);
        //Task<IEnumerable<User>> GetListUsersAsync(int skip, int take, CancellationToken ct);
        //Task RegisterUser(User user, CancellationToken ct);
        //Task UpdateAsync(User user, CancellationToken ct);
        //Task DeleteAsync(Guid id, CancellationToken ct);

    }
}
