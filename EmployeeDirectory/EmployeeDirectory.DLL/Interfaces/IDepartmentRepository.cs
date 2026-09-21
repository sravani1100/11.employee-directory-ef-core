using EmployeeDirectory.Common.Entities;

namespace EmployeeDirectory.DAL.Interfaces;

public interface IDepartmentRepository
{
    Department Add(Department department);

    Task<List<Department>> GetAllAsync();

    Task<Department?> GetDepartmentByLocationIdAsync(int locationId);

    Task<int> GetDepartmentIdByNameAsync(string departmentName);

    Task<Department?> GetDepartmentByIdAsync(int departmentId);
}

