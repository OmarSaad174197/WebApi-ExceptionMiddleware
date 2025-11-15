namespace ExceptionHandlingMiddleware.ExceptionHandling.Exceptions;

public class UnAuthorizedException : Exception
{
    public UnAuthorizedException() : base() { }
    public UnAuthorizedException(string? message) : base(message) { }

}
