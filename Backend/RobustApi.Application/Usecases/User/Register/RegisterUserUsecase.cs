using FluentValidation;
using Microsoft.AspNetCore.Identity;
using RobustApi.Application.DTOs.User.Register;
using RobustApi.Application.Exceptions.User;
using RobustApi.Application.Mapping;
using RobustApi.Domain.Interfaces.Repositories;

namespace RobustApi.Application.Usecases.User.Register
{
    public class RegisterUserUsecase(IUserRepository repository, IValidator<RequestRegisterUser> validator)
    {
        private readonly IUserRepository _repository = repository;
        private readonly PasswordHasher<Domain.Entities.User> _passwordHasher = new();
        private readonly IValidator<RequestRegisterUser> _validator = validator;

        public async Task<ResponseRegisterUser> ExecutarAsync(RequestRegisterUser request, CancellationToken ct)
        {
            // 1. Validação de Regra de Negócio
            await Validate(request, ct);

            // 2. Mapeamento Request -> Entidade
            var user = UserMapping.RequestToUser(request);

            // 3. Segurança (Hash)
            user.Password = _passwordHasher.HashPassword(user, request.Password);

            // 4. Persistência
            await _repository.RegisterUser(user, ct);

            // 5. Mapeamento Entidade -> Response
            return UserMapping.UserToResponse(user);
        }

        private async Task Validate(RequestRegisterUser request, CancellationToken ct)
        {
            var result = await _validator.ValidateAsync(request, ct);

            var emailExist = await _repository.GetByEmail(request.Email, ct);
            if (emailExist != null)
                throw new RegisterUserExceptions();

            if (!result.IsValid)
            {
                var errorMessages = result.Errors.Select(e => e.ErrorMessage).ToList();

                throw new ErrorOnValidationExceptions(errorMessages);
            }
        }


    }
}
