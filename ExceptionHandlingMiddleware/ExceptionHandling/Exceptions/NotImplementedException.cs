namespace ExceptionHandlingMiddleware.ExceptionHandling.Exceptions;

public class NotImplementedException : Exception
{
    public NotImplementedException() : base() { }
    public NotImplementedException(string? message) : base(message) { }

}
