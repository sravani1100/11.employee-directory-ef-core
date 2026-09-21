using EmployeeDirectory.Common.Entities;
using EmployeeDirectory.DAL.DBConnection.Helper;
using EmployeeDirectory.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.DAL.Repository;

public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _context;
    public ProjectRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Project>> GetAllAsync()
    {
        return await _context.Projects
            .AsNoTracking()
            .OrderBy(p => p.ProjectName)
            .ToListAsync();
    }

    public async Task<Project?> GetProjectByEmployeeIdAsync(int employeeId)
    {
        return await _context.EmployeeProjects
            .AsNoTracking()
            .Where(ep => ep.EmployeeId == employeeId)
            .Select(ep => ep.Project)
            .FirstOrDefaultAsync();
    }

    public async Task<int> GetProjectIdByNameAsync(string projectName)
    {
        return await _context.Projects
            .AsNoTracking()
            .Where(p => p.ProjectName == projectName)
            .Select(p => p.ProjectId)
            .FirstOrDefaultAsync();
    }
}

