namespace RobustApi.Application.DTOs.User.ListUsers
{
    public record ListUsersResponse(Guid Id, string Nome, string Email, bool Ativo);

    // Objeto de paginação para o frontend (Blazor) saber quantas páginas existem
    public record PageResponse<T>(IEnumerable<T> Itens, int CurrentPage, int TotalPages);
}
