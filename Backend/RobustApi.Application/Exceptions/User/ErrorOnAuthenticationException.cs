
using RobustApi.Application.Exceptions.BaseException;
using System.Net;

namespace RobustApi.Application.Exceptions.User
{
    public class ErrorOnAuthenticationException : RobustApiExceptions
    {
        public ErrorOnAuthenticationException() : base("User not authenticated or token invalid.") { }
     
        public override IList<string> GetErrorMessages() => [Message];

        public override HttpStatusCode GetStatusCode() => HttpStatusCode.Unauthorized;
    }
}
