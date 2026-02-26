using RobustApi.Domain.Entities;

namespace RobustApi.Domain.Interfaces.Services.LoggedUser
{
    public interface ILoggedUser
    {
        public Task<User> User();
    }
}
