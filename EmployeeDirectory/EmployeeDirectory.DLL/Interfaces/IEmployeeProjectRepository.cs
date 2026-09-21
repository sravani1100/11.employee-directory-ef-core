using EmployeeDirectory.Common.Entities;

namespace EmployeeDirectory.DAL.Interfaces;

public interface IEmployeeProjectRepository
{
    void AddEmployeeProject(EmployeeProject employeeProject);

    Task<bool> IsExistsAsync(int employeeId, int projectId);
}

