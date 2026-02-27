
using RobustApi.Application.DTOs.User.Update;
using RobustApi.Application.Exceptions.Resouces;
using RobustApi.Application.Exceptions.User;
using RobustApi.Application.Validator;
using RobustApi.Domain.Interfaces.Repositories;
using RobustApi.Domain.Interfaces.Services.LoggedUser;

namespace RobustApi.Application.Usecases.User.Update
{
    public class UpdateUserUsecase(ILoggedUser loggedUser, IUserRepository repository)
    {
        private readonly ILoggedUser _loggedUser = loggedUser;
        private readonly IUserRepository _repository = repository;


        public async Task Execute(UpdateUserRequest request, CancellationToken ct)
        {
            var loggedUser = await _loggedUser.User();

            await Validate(request, loggedUser.Email, ct);

            var user = await _repository.GetByIdAsync(loggedUser.Id, ct);

            user.Name = request.Name;
            user.Email = request.Email;

            await _repository.Update(user, ct);
        }

        private async Task Validate(UpdateUserRequest request, string email, CancellationToken ct)
        {
            var validator = new UpdateUserValidator();

            var result = await validator.ValidateAsync(request, ct);

            if (email.Equals(request.Email))
            {
                result.Errors.Add(new FluentValidation.Results.ValidationFailure("email", ResourceMessagesException.EMAIL_SAME_CURRENT));
            }
            else
            {
                var existEmail = await _repository.ExistActiveUserWithEmail(request.Email, ct);
                if (existEmail)
                    result.Errors.Add(new FluentValidation.Results.ValidationFailure("email", ResourceMessagesException.EMAIL_ALREADY_REGISTER));
            }

            if (!result.IsValid)
            {
                var errorMessages = result.Errors.Select(error => error.ErrorMessage).ToList();

                throw new ErrorOnValidationExceptions(errorMessages);
            }
        }
    }
}
