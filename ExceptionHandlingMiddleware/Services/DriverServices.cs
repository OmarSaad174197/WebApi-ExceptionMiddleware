using ExceptionHandlingMiddleware.Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace ExceptionHandlingMiddleware.Services;

public class DriverServices : IDriverService
{
    private readonly AppDbContext _context;
    public DriverServices(AppDbContext context)
    {
        _context = context;
    }
    public async Task<Driver> AddDriverAsync(Driver driver)
    {
        var result = await _context.Drivers.AddAsync(driver);
        await SaveChangesAsync();
        return result.Entity;
    }

    public async Task<bool> DeleteDriverAsync(int id)
    {
        var driverToDelete = await GetDriverByIdAsync(id);
        _context.Drivers.Remove(driverToDelete);
        await SaveChangesAsync();
        return driverToDelete != null ? true : false;
    }

    public async Task<Driver?> GetDriverByIdAsync(int id)
    {
        var driver = await _context.Drivers.FirstOrDefaultAsync( d => d.Id == id);
        return driver != null ? driver : null;
    }

    public async Task<IEnumerable<Driver>> GetDriversAsync()
    {
        var driversList = _context.Drivers.ToListAsync();
        return await driversList;
    }

    public async Task<Driver> UpdateDriverAsync(Driver driver)
    {
        var result = _context.Drivers.Update(driver);
        await SaveChangesAsync();
        return result.Entity;
    }

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
}
