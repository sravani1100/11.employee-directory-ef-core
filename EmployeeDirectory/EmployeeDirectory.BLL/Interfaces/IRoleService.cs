
using EmployeeDirectory.Common.Entities;

namespace EmployeeDirectory.BLL.Interfaces;

public interface IRoleService
{
    Task<Role> AddRoleAsync(Role role, Location location, Department department);

    Task<List<Role>> GetAllRolesAsync();

    Task<List<string>> GetRolesByDepartmentAndLocationAsync(int departmentId, int locationId);

    Task<Role?> GetRoleByEmployeeIdAsync(int employeeId);

    Task<int> GetRoleIdByNameAsync(string roleName);

    Task<bool> IsRoleExistsAsync(int departmentId, string roleName);
}