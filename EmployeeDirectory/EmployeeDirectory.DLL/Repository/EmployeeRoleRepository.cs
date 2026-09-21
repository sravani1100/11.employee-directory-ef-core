using EmployeeDirectory.Common.Entities;
using EmployeeDirectory.DAL.DBConnection.Helper;
using EmployeeDirectory.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.DAL.Repository;

public class EmployeeRoleRepository : IEmployeeRoleRepository
{
    private readonly AppDbContext _context;
    public EmployeeRoleRepository(AppDbContext context)
    {
        _context = context;
    }

    public void AddEmployeeRole(EmployeeRole employeeRole)
    {
        _context.EmployeeRoles.Add(employeeRole);
    }

    public async Task<bool> IsExistsAsync(int employeeId, int roleId)
    {
        return await _context.EmployeeRoles
            .AnyAsync(er => er.EmployeeId == employeeId && er.RoleId == roleId);
    }
}

