using EmployeeDirectory.Common.Entities;

namespace EmployeeDirectory.BLL.Interfaces;

public interface IProjectService
{
    Task<List<string>> GetAllAsync();

    Task<Project?> GetProjectByEmployeeIdAsync(int employeeId);

    Task<int> GetProjectIdByNameAsync(string projectName);
}

