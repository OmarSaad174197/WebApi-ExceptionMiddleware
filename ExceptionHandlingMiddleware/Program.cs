using ExceptionHandlingMiddleware.Configurations;
using ExceptionHandlingMiddleware.ExceptionHandling;

namespace ExceptionHandlingMiddleware;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.ConfigureServices(builder.Configuration);
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            app.AddGlobalErrorHandler(); // to enable the exception handling middleware
        }

        app.UseHttpsRedirection();

        app.UseAuthentication();

        app.UseAuthorization();

        app.MapControllers();

        app.AddGlobalErrorHandler();
        
        app.Run();
    }
}
