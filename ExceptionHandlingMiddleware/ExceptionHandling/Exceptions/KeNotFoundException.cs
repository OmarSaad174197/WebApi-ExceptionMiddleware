namespace ExceptionHandlingMiddleware.ExceptionHandling.Exceptions;

public class KeNotFoundException : Exception
{
    public KeNotFoundException() : base() { }
    public KeNotFoundException(string? message) : base(message) { }

}
