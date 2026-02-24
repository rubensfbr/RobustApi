
namespace RobustApi.Application.DTOs.User.ListUsers
{
    public record ListUsersResponse(Guid Id, string Name, string Email, bool Active);
}
