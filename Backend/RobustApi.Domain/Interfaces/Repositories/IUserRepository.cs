using RobustApi.Domain.Entities;

namespace RobustApi.Domain.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task RegisterUser(User user, CancellationToken ct);

        Task<User?> GetByEmail(string email, CancellationToken ct);

        Task<IEnumerable<User>> GetListUsersAsync(int skip, int take, CancellationToken ct);




        //Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken ct);
        //Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct);
        //Task<IEnumerable<Usuario>> ListarTodosAsync(int skip, int take, CancellationToken ct);
        //Task AdicionarAsync(Usuario usuario, CancellationToken ct);
        //Task AtualizarAsync(Usuario usuario, CancellationToken ct);
        //Task DeletarAsync(Guid id, CancellationToken ct);

    }
}
