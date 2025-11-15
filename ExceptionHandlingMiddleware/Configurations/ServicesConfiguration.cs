using ExceptionHandlingMiddleware.Data;
using ExceptionHandlingMiddleware.Services;
using Microsoft.EntityFrameworkCore;

namespace ExceptionHandlingMiddleware.Configurations;

/// <summary>
/// Service Configuration Extensions instead of configuring in Program.cs for separtion of concerns.
/// </summary>
public static class ServicesConfiguration
{
    public static void ConfigureServices(this IServiceCollection services, IConfiguration config)
    {
            // Add services to the container.
            services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("DefaultConnection")));
            // Configure Driver Service
            services.AddScoped<IDriverService, DriverServices>();
    }
}
