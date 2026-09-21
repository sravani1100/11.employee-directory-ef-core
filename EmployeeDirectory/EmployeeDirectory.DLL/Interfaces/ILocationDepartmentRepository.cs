using EmployeeDirectory.Common.Entities;

namespace EmployeeDirectory.DAL.Interfaces;

public interface ILocationDepartmentRepository
{
    void AddLocationDepartment(LocationDepartment locationDepartment);

    Task<List<LocationDepartment>> GetAllAsync();

    Task<bool> IsExistsAsync(int locationId, int departmentId);
}

