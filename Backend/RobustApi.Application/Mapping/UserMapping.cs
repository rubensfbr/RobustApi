using RobustApi.Application.DTOs.User.Register;
using RobustApi.Domain.Entities;
using System.Linq.Expressions;

namespace RobustApi.Application.Mapping
{
    public static class UserMapping
    {
        public static ResponseRegisterUser UserToResponse(User user) => new (user.Name);
      
        public static User RequestToUser(RequestRegisterUser request)
        {
            return new User
            {
               Name = request.Name,
               Email = request.Email,
            };
        }
    }

}
