using RobustApi.Application.DTOs.User.ListUsers;
using RobustApi.Domain.Interfaces;

namespace RobustApi.Application.Usecases.User.ListUsers
{
    public class ListUsersUseCase(IUserRepository repository)
    {
        private readonly IUserRepository _repository = repository;

        public async Task<PageResponse<ListUsersResponse>> ExecuteAsync(
            ListUsersRequest request,
            CancellationToken ct)
        {
            // Cálculo do Skip: (Pagina 1 - 1) * 10 = 0 | (Pagina 2 - 1) * 10 = 10
            int skip = (request.Page - 1) * request.ItensByPage;
            int take = request.ItensByPage;

            var users = await _repository.GetListUsersAsync(skip, take, ct);

            // Mapeia para o DTO de resposta (escondendo a senha)
            var listDto = users.Select(u => new ListUsersResponse(
                u.Id, u.Name, u.Email, u.Active));

            // Em uma API real, você também faria um "_repository.ContarTotalAsync()" 
            // para preencher o TotalPaginas. Aqui vamos simplificar:
            return new PageResponse<ListUsersResponse>(listDto, request.Page, 0);
        }
    }

}
