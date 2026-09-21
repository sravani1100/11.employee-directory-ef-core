using EmployeeDirectory.Common.Entities;
using EmployeeDirectory.DAL.DBConnection.Helper;
using EmployeeDirectory.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.DAL.Repository;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly AppDbContext _context;
    public DepartmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public Department Add(Department department)
    {
        _context.Departments.Add(department);
        return department;
    }

    public async Task<List<Department>> GetAllAsync()
    {
        return await _context.Departments
            .AsNoTracking()
            .OrderBy(d => d.DepartmentName)
            .ToListAsync();
    }

    public async Task<Department?> GetDepartmentByLocationIdAsync(int locationId)
    {
        return await _context.LocationDepartments
            .AsNoTracking()
            .Where(ld => ld.LocationId == locationId)
            .Select(ld => ld.Department)
            .FirstOrDefaultAsync();
    }

    public async Task<int> GetDepartmentIdByNameAsync(string departmentName)
    {
        return await _context.Departments
            .AsNoTracking()
            .Where(d => d.DepartmentName == departmentName)
            .Select(d => d.DepartmentId)
            .FirstOrDefaultAsync();
    }

    public async Task<Department?> GetDepartmentByIdAsync(int departmentId)
    {
        return await _context.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.DepartmentId == departmentId);
    }
}
