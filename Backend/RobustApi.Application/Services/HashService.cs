using Microsoft.AspNetCore.Identity;
using RobustApi.Domain.Entities;

namespace RobustApi.Application.Services
{
    public class HashService
    {
        // O tipo <User> serve para o Identity vincular o log de erros, se necessário
        private readonly PasswordHasher<User> _hasher = new();

        public string GenerateHash(User user, string purePassword)
        {
            // Este método já gera o Salt, mistura com a senha e retorna o Hash final
            return _hasher.HashPassword(user, purePassword);
        }

        public bool VerificarSenha(User user, string passwordEntered)
        {
            // Ele pega o hash que está no objeto usuario e compara com a senha digitada
            var resultado = _hasher.VerifyHashedPassword(user, user.Password, passwordEntered);

            return resultado == PasswordVerificationResult.Success;
        }
    }
}
