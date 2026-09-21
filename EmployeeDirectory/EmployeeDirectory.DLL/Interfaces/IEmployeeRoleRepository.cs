using EmployeeDirectory.Common.Entities;

namespace EmployeeDirectory.DAL.Interfaces;

public interface IEmployeeRoleRepository
{
    void AddEmployeeRole(EmployeeRole employeeRole);

    Task<bool> IsExistsAsync(int employeeId, int roleId);
}

