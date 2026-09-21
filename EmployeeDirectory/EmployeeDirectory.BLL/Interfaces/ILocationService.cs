using EmployeeDirectory.Common.Entities;

namespace EmployeeDirectory.BLL.Interfaces;

public interface ILocationService
{
    Location AddLocation(Location location);

    Task<Location?> GetLocationByIdAsync(int locationId);

    Task<List<string>> GetAllAsync();

    Task<List<string>> GetLocationsAsync();

    Task<Location?> GetLocationByDepartmentIdAsync(int departmentId);

    Task<int> GetLocationIdByNameAsync(string locationName);
}

