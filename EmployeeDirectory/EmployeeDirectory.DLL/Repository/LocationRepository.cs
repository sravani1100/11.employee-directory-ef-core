using EmployeeDirectory.Common.Entities;
using EmployeeDirectory.DAL.DBConnection.Helper;
using EmployeeDirectory.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.DAL.Repository;

public class LocationRepository : ILocationRepository
{
    private readonly AppDbContext _context;
    public LocationRepository(AppDbContext context)
    {
        _context = context;
    }

    public Location Add(Location location)
    {
        _context.Locations.Add(location);

        return location;
    }

    public async Task<List<Location>> GetAllAsync()
    {
        return await _context.Locations
            .AsNoTracking()
            .OrderBy(l => l.LocationName)
            .ToListAsync();
    }

    public async Task<Location?> GetLocationByDepartmentIdAsync(int departmentId)
    {

        return await _context.LocationDepartments
            .AsNoTracking()
            .Where(ld => ld.DepartmentId == departmentId)
            .Select(ld => ld.Location)
            .FirstOrDefaultAsync();
    }

    public async Task<int> GetLocationIdByNameAsync(string locationName)
    {
        return await _context.Locations
            .AsNoTracking()
            .Where(l => l.LocationName == locationName)
            .Select(l => l.LocationId)
            .FirstOrDefaultAsync();
    }

    public async Task<Location?> GetLocationByIdAsync(int locationId)
    {
        return await _context.Locations
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.LocationId == locationId);
    }
}


