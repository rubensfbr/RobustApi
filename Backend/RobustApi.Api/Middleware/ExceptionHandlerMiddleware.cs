using RobustApi.Application.DTOs.Error;
using RobustApi.Application.Exceptions.BaseException;
using RobustApi.Application.Exceptions.Resouces;

public class ExceptionHandlerMiddleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next;

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (RobustApiExceptions ex)
        {
            await HandleProjectException(context, ex);
        }
        catch (Exception)
        {
            await ThrowUnknownException(context);
        }
    }

    private static async Task HandleProjectException(HttpContext context, RobustApiExceptions exception)
    {
        context.Response.StatusCode = (int)exception.GetStatusCode();
        context.Response.ContentType = "application/json";
        var response = new ResponseErrorJson(exception.GetErrorMessages());
        await context.Response.WriteAsJsonAsync(response);
    }

    private static async Task ThrowUnknownException(HttpContext context)
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";
        var response = new ResponseErrorJson(ResourceMessagesException.UNKNOWN_ERROR);
        await context.Response.WriteAsJsonAsync(response);
    }
}
