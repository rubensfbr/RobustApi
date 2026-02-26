using Microsoft.AspNetCore.Identity;
using RobustApi.Application.DTOs.User.Login;
using RobustApi.Application.Exceptions.User;
using RobustApi.Domain.Interfaces.Repositories;
using RobustApi.Domain.Interfaces.Security.Tokens;

namespace RobustApi.Application.Usecases.User.Login
{
    public class LoginUserUseCase(IUserRepository repository, IAccessTokenGenerator accessTokenGenerator)
    {
        private readonly IUserRepository _repository = repository;
        private readonly IAccessTokenGenerator _accessTokenGenerator = accessTokenGenerator;
        private readonly PasswordHasher<Domain.Entities.User> _hasher = new();

        public async Task<LoginResponse> ExecutarAsync(LoginRequest request, CancellationToken ct)
        {
            // 1. Busca o usuário
            var user = await _repository.GetByEmail(request.Email, ct) ?? throw new LoginExceptions();

            // 2. Valida a Senha (Hashed)
            var result = _hasher.VerifyHashedPassword(user, user.Password, request.Password);
            if (result == PasswordVerificationResult.Failed) throw new LoginExceptions();

            // 3. Gera o Token JWT
            var accessToken =  _accessTokenGenerator.Generate(user.Id);

            return new LoginResponse(accessToken, user.Name);
        }
    }
}
