using RobustApi.Application.Exceptions.BaseException;
using System.Net;

namespace RobustApi.Application.Exceptions.User
{
    public class LoginExceptions : RobustApiExceptions
    {
        public LoginExceptions() : base("Credenciais inválidas.") { }

        public override IList<string> GetErrorMessages() => [Message];

        public override HttpStatusCode GetStatusCode() => HttpStatusCode.Unauthorized;
    }

}
