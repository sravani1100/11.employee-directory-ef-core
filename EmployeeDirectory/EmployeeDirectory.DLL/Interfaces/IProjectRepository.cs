using EmployeeDirectory.Common.Entities;

namespace EmployeeDirectory.DAL.Repositories;

public interface IProjectRepository
{
   Task<List<Project>> GetAllAsync();

    Task<Project?> GetProjectByEmployeeIdAsync(int employeeId);

    Task<int> GetProjectIdByNameAsync(string projectName);
}

