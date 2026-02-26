
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using RobustApi.Domain.Entities;
using RobustApi.Domain.Interfaces.Services.LoggedUser;
using RobustApi.Infrastructure.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace RobustApi.Infrastructure.Services.LoggedUser
{
    public class LoggedUser(AppDbContext context, IHttpContextAccessor contextAccessor) : ILoggedUser

    // Para IHttpContextAccessor adiciona "builder.Services.AddHttpContextAccessor()" no Program.cs;
    {
        private readonly AppDbContext _context = context;
        private readonly IHttpContextAccessor _contextAccessor = contextAccessor;
        public async Task<User> User()
        {
            //var token = _contextAccessor.HttpContext!.Request.Headers.Authorization.ToString()["Bearer ".Length..].Trim();

            var identifier = _contextAccessor.HttpContext!.User.FindFirst(ClaimTypes.NameIdentifier)!.Value;

            if (string.IsNullOrEmpty(identifier))
                throw new Exception("User not authenticated or token invalid.");

            //var tokenHandler = new JwtSecurityTokenHandler();

            //var jwtSecurityToken = tokenHandler.ReadJwtToken(token);

            //var identifier = jwtSecurityToken.Claims.First(c => c.Type == ClaimTypes.Sid).Value;

            var userId = Guid.Parse(identifier);

            return await _context.User
                .AsNoTracking()
                .FirstAsync(user => user.Active && user.Id == userId);
        }
    }
}
