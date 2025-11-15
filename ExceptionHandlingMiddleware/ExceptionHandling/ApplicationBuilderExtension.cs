namespace ExceptionHandlingMiddleware.ExceptionHandling;

public static class ApplicationBuilderExtension
{
    public static IApplicationBuilder AddGlobalErrorHandler (this IApplicationBuilder appBuilder)
        => appBuilder.UseMiddleware<ExceptionHandlingMiddleware>();
}
