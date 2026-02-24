
namespace RobustApi.Application.DTOs.PageResponse
{
    // Objeto de paginação para o frontend (Blazor) saber quantas páginas existem
    public record ListResponse<T>(IEnumerable<T> Itens, int CurrentPage, int TotalPages);
}
