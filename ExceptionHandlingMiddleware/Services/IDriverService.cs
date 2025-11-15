using Models;

namespace ExceptionHandlingMiddleware.Services;

public interface IDriverService
{
    Task<IEnumerable<Driver>> GetDriversAsync();
    Task<Driver?> GetDriverByIdAsync(int id);
    Task<Driver> AddDriverAsync(Driver driver);
    Task<Driver> UpdateDriverAsync(Driver driver);
    Task<bool> DeleteDriverAsync(int id);
    Task<int> SaveChangesAsync();
}
