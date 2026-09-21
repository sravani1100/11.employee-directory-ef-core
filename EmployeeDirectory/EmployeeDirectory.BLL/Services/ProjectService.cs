using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.Common.Entities;
using EmployeeDirectory.Common.Exceptions;
using EmployeeDirectory.DAL.Interfaces;

namespace EmployeeDirectory.BLL.Services;

public class ProjectService : IProjectService
{
    private readonly IUnitOfWork _unitOfWork;
    public ProjectService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<string>> GetAllAsync()
    {
        List<Project> projects = await _unitOfWork.Projects.GetAllAsync();
        if (projects.Count == 0)
            throw new ResourceNotFoundException("No Project Found.");

        return projects
            .Select(p => p.ProjectName)
            .ToList();
    }

    public async Task<Project?> GetProjectByEmployeeIdAsync(int employeeId)
    {
        if (employeeId <= 0)
            throw new InvalidFieldException("Please provide valid EmployeeId.");

        Project? project = await _unitOfWork.Projects.GetProjectByEmployeeIdAsync(employeeId);
        if (project == null)
            throw new ResourceNotFoundException($"No Project Found For Employee Id {employeeId}.");

        return project;
    }

    public async Task<int> GetProjectIdByNameAsync(string projectName)
    {
        if (string.IsNullOrWhiteSpace(projectName))
            throw new InvalidFieldException("Please provide valid project name.");

        int projectId = await _unitOfWork.Projects.GetProjectIdByNameAsync(projectName);
        if (projectId == 0)
            throw new ResourceNotFoundException($"ProjectId not found with project name {projectName}");

        return projectId; 
    }
}

