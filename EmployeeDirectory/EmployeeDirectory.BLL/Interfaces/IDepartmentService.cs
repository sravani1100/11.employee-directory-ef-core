using EmployeeDirectory.Common.Entities;

namespace EmployeeDirectory.BLL.Interfaces;

public interface IDepartmentService
{
    Department AddDepartment(Department department);

    Task<List<string>> GetAllAsync();

    Task<List<string>> GetDepartmentsAsync();

    Task<Department?> GetDepartmentByLocationIdAsync(int locationId);

    Task<int> GetDepartmentIdByNameAsync(string departmentName);

    Task<Department?> GetDepartmentByIdAsync(int departmentId);
}

