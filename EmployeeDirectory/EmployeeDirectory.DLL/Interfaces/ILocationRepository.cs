using EmployeeDirectory.Common.Entities;

namespace EmployeeDirectory.DAL.Interfaces;

public interface ILocationRepository
{
    Location Add(Location location);

    Task<List<Location>> GetAllAsync();

    Task<Location?> GetLocationByDepartmentIdAsync(int departmentId);

    Task<int> GetLocationIdByNameAsync(string locationName);

    Task<Location?> GetLocationByIdAsync(int locationId);
}


