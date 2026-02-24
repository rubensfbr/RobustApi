using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RobustApi.Application.DTOs.User.Login;
using RobustApi.Application.Exceptions.User;
using RobustApi.Domain.Interfaces.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RobustApi.Application.Usecases.User.Login
{
    public class LoginUserUseCase(IUserRepository repository, IConfiguration config)
    {
        private readonly IUserRepository _repository = repository;
        private readonly IConfiguration _config = config;
        private readonly PasswordHasher<Domain.Entities.User> _hasher = new();

        public async Task<LoginResponse> ExecutarAsync(LoginRequest request, CancellationToken ct)
        {
            // 1. Busca o usuário
            var user = await _repository.GetByEmail(request.Email, ct) ?? throw new LoginExceptions();

            // 2. Valida a Senha (Hashed)
            var result = _hasher.VerifyHashedPassword(user, user.Password, request.Password);
            if (result == PasswordVerificationResult.Failed) throw new LoginExceptions();

            // 3. Gera o Token JWT
            return GenerateToken(user);
        }

        private LoginResponse GenerateToken(Domain.Entities.User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JwtSettings:Secret"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expira = DateTime.UtcNow.AddHours(double.Parse(_config["JwtSettings:ExpiracaoHoras"]!));

            var claims = new[] {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
           // new Claim(JwtRegisteredClaimNames.Email, user.Email),
           //  new Claim("Nome", user.Name),
           // new Claim(ClaimTypes.Role, "Admin") // Exemplo de Role
        };

            var token = new JwtSecurityToken(
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                claims: claims,
                expires: expira,
                signingCredentials: creds
            );

            return new LoginResponse(new JwtSecurityTokenHandler().WriteToken(token), user.Name);
        }
    }

}
