using RobustApi.Application.DTOs.Page;
using RobustApi.Application.DTOs.PageResponse;
using RobustApi.Application.DTOs.User.ListUsers;
using RobustApi.Domain.Interfaces.Repositories;

namespace RobustApi.Application.Usecases.User.ListUsers
{
    public class ListUsersUseCase(IUserRepository repository)
    {
        private readonly IUserRepository _repository = repository;

        public async Task<ListResponse<ListUsersResponse>> ExecuteAsync(
            int page,
            int itemsByPage,
            CancellationToken ct)
        {
            var (skip, take) = ListRequest.GetPages(page, itemsByPage);

            var users = await _repository.GetListUsersAsync(skip, take, ct);

            // Mapeia para o DTO de resposta (escondendo a senha)
            var listUserDto = users.Select(u => new ListUsersResponse(
                u.Id, u.Name, u.Email, u.Active));

            // Em uma API real, você também faria um "_repository.ContarTotalAsync()" 
            // para preencher o TotalPaginas. Aqui vamos simplificar:
            return new ListResponse<ListUsersResponse>(listUserDto, page, 0);
        }
    }

}
