using EmployeeDirectory.Common.Entities;

namespace EmployeeDirectory.DAL.Interfaces;

public interface IRoleRepository
{
    Role Add(Role role);

    Task<List<Role>> GetAllAsync();

    Task<Role?> GetRoleByEmployeeIdAsync(int employeeId);

    Task<int> GetRoleIdByNameAsync(string roleName);

    Task<bool> IsRoleExistsAsync(int departmentId, string roleName);
}
