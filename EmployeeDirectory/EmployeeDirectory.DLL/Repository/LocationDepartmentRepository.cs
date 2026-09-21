using EmployeeDirectory.Common.Entities;
using EmployeeDirectory.DAL.DBConnection.Helper;
using EmployeeDirectory.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.DAL.Repository;

public class LocationDepartmentRepository : ILocationDepartmentRepository
{
    private readonly AppDbContext _context;
    public LocationDepartmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public void AddLocationDepartment(LocationDepartment locationDepartment)
    {
        _context.LocationDepartments.Add(locationDepartment);
    }

    public async Task<List<LocationDepartment>> GetAllAsync()
    {
        return await _context
            .LocationDepartments
            .AsNoTracking()
            .OrderBy(ld => ld.LocationDepartmentId)
            .ToListAsync();
    }

    public async Task<bool> IsExistsAsync(int locationId, int departmentId)
    {
        return await _context.LocationDepartments
            .AnyAsync(ld => ld.LocationId == locationId && ld.DepartmentId == departmentId);
    }
}

