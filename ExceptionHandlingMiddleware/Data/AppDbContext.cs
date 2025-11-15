using Microsoft.EntityFrameworkCore;
using Models;

namespace ExceptionHandlingMiddleware.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options): base(options) {}
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }
    public DbSet<Driver> Drivers { get; set; }
}
