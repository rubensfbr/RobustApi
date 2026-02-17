using System.Net;

namespace RobustApi.Application.Exceptions.BaseException
{
    public abstract class RobustApiExceptions(string message) : SystemException(message)
    {
        public abstract IList<string> GetErrorMessages();
        public abstract HttpStatusCode GetStatusCode();
    }

}
