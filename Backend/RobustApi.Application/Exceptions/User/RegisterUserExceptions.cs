using RobustApi.Application.Exceptions.BaseException;
using RobustApi.Application.Exceptions.Resouces;
using System.Net;

namespace RobustApi.Application.Exceptions.User
{
    public class RegisterUserExceptions : RobustApiExceptions
    {
        public RegisterUserExceptions() : base(ResourceMessagesException.EMAIL_ALREADY_REGISTER) { }

        public override IList<string> GetErrorMessages() => [Message];

        public override HttpStatusCode GetStatusCode() => HttpStatusCode.BadRequest;

    }
}
