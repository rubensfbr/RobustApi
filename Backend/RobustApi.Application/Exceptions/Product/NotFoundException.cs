using RobustApi.Application.Exceptions.BaseException;
using System.Net;

namespace RobustApi.Application.Exceptions.Product
{
    public class NotFoundException : RobustApiExceptions
    {
        public NotFoundException() : base("") { }


        public override IList<string> GetErrorMessages() => [Message];

        public override HttpStatusCode GetStatusCode() => HttpStatusCode.NotFound;
    }

}
