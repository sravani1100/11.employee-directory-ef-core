using EmployeeDirectory.Common.Entities;
using EmployeeDirectory.DAL.DBConnection.Helper;
using EmployeeDirectory.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.DAL.Repository;

public class RoleRepository : IRoleRepository
{
    private readonly AppDbContext _context;
    public RoleRepository(AppDbContext context)
    {
        _context = context;
    }

    public Role Add(Role role)
    {
        _context.Roles.Add(role);
        return role;
    }

    public async Task<List<Role>> GetAllAsync()
    {
        return await _context.Roles
            .AsNoTracking()
            .OrderBy(r => r.RoleName)
            .ToListAsync();
    }

    public async Task<Role?> GetRoleByEmployeeIdAsync(int employeeId)
    {
        return await _context.EmployeeRoles
            .AsNoTracking()
            .Where(er => er.EmployeeId == employeeId)
            .Select(er => er.Role)
            .FirstOrDefaultAsync();
    }

    public async Task<int> GetRoleIdByNameAsync(string roleName)
    {
        return await _context.Roles
            .AsNoTracking()
            .Where(r => r.RoleName == roleName)
            .Select(r => r.RoleId)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> IsRoleExistsAsync(int departmentId, string roleName)
    {
        return await _context.Roles
            .AnyAsync(r => r.DepartmentId == departmentId && 
                      r.RoleName == roleName);
    }
}

