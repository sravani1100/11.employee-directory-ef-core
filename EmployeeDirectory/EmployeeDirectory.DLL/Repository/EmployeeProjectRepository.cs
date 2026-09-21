using EmployeeDirectory.Common.Entities;
using EmployeeDirectory.DAL.DBConnection.Helper;
using EmployeeDirectory.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.DAL.Repository;

public class EmployeeProjectRepository : IEmployeeProjectRepository
{
    private readonly AppDbContext _context;

    public EmployeeProjectRepository(AppDbContext context)
    {
        _context = context;
    }

    public void AddEmployeeProject(EmployeeProject employeeProject)
    {
        _context.EmployeeProjects.Add(employeeProject);
    }
      
    public async Task<bool> IsExistsAsync(int employeeId, int projectId)
    {
        return await _context.EmployeeProjects
            .AnyAsync(ep => ep.EmployeeId == employeeId && ep.ProjectId == projectId);
    }
}

