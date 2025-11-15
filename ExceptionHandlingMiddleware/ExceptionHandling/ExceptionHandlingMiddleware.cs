using System.Net;
using System.Text.Json;
using ExceptionHandlingMiddleware.ExceptionHandling.Exceptions;
namespace ExceptionHandlingMiddleware.ExceptionHandling;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context); // call the next middleware
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occured while processing the request.");
            await HandleExceptionAsync(context, ex);
        }
    }
    /// <summary>
    /// This method handles the exception and writes the appropriate response.
    /// </summary>
    /// <param name="context"></param>
    /// <param name="exception"></param>
    /// <returns></returns>
    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        HttpStatusCode status;
        string message = " ";
        var exceptionType = exception.GetType();

        switch (exceptionType)
        {
            case Type when exceptionType == typeof(BadRequestException) :
                status = HttpStatusCode.BadRequest;
                message = exception.Message;
                break;

            case Type when exceptionType == typeof(NotFoundException) :
                status = HttpStatusCode.NotFound;
                message = exception.Message;
                break;
            
            case Type when exceptionType == typeof(KeNotFoundException) :
                status = HttpStatusCode.NotFound;
                message = exception.Message;
                break;

            case Type when exceptionType == typeof(UnAuthorizedException) :
                status = HttpStatusCode.Unauthorized;
                message = exception.Message;
                break;
            
            case Type when exceptionType == typeof(System.NotImplementedException) :
                status = HttpStatusCode.NotImplemented;
                message = exception.Message;
                break;
            
            default :
                status = HttpStatusCode.InternalServerError;
                message = "Internal Server Error from the middleware.";
                break;
        }
        
        var exceptionResult = JsonSerializer.Serialize(new {error = message});
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int) status;

        return context.Response.WriteAsync(exceptionResult);
    }

}
