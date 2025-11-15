using ExceptionHandlingMiddleware.Services;
using Microsoft.AspNetCore.Mvc;
using Models;

namespace ExceptionHandlingMiddleware.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DriverController : ControllerBase
    {
        private readonly IDriverService _service;
        public DriverController(IDriverService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDrivers()
        {
            var driversList = await _service.GetDriversAsync();
            return driversList != null ? Ok(driversList) : NotFound("No Drivers Found, Please Add Drivers then try again");
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDriverById(int id)
        {
            var driver = await _service.GetDriverByIdAsync(id);
            return driver != null ? Ok(driver) : NotFound($"Driver with Id = {id} does not exist");
        }

        [HttpPost]
        public async Task<IActionResult> AddDriver (Driver driver)
        {
            var addedDriver = await _service.AddDriverAsync(driver);
            return CreatedAtAction(nameof(GetDriverById), new {id = addedDriver.Id}, addedDriver);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateDriver(Driver driver)
        {
            var updatedDriver = await _service.UpdateDriverAsync(driver);
            return updatedDriver != null ? NoContent() : NotFound($"Driver with Id = {driver.Id} does not exist");
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult>DeleteDriver(int id)
        {
            var driverToDelete = await _service.DeleteDriverAsync(id);
            return driverToDelete ? NoContent() : NotFound($"Driver with Id = {id} does not exist");
        }
    }
}
