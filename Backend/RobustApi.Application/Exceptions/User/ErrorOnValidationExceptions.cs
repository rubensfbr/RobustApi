using RobustApi.Application.Exceptions.BaseException;
using System.Net;

namespace RobustApi.Application.Exceptions.User
{
    public class ErrorOnValidationExceptions(IList<string> errorMessages) : RobustApiExceptions(string.Empty)
    {
        private readonly IList<string> _errorMessages = errorMessages;

        public override IList<string> GetErrorMessages() => _errorMessages;

        public override HttpStatusCode GetStatusCode() => HttpStatusCode.BadRequest;
    }

}
