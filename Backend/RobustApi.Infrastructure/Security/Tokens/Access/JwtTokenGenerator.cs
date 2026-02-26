
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RobustApi.Domain.Interfaces.Security.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RobustApi.Infrastructure.Security.Tokens.Access
{
    public class JwtTokenGenerator(IConfiguration config) : IAccessTokenGenerator
    {
        private readonly IConfiguration _config = config;

        public string Generate(Guid UserId)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JwtSettings:Secret"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expira = DateTime.UtcNow.AddHours(double.Parse(_config["JwtSettings:ExpiracaoHoras"]!));

            var claims = new[] {
            new Claim(JwtRegisteredClaimNames.Sub, UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // Adicione um ID único para o Token
           };

            var token = new JwtSecurityToken(
                claims: claims,
                expires: expira,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

// new Claim(JwtRegisteredClaimNames.Email, user.Email),
//  new Claim("Nome", user.Name),
// new Claim(ClaimTypes.Role, "Admin") // Exemplo de Role
