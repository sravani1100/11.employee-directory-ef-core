using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.Common.Entities;
using EmployeeDirectory.Common.Exceptions;
using EmployeeDirectory.DAL.Interfaces;

namespace EmployeeDirectory.BLL.Services;

public class LocationService : ILocationService
{
    private readonly IUnitOfWork _unitOfWork;
    public LocationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Location AddLocation(Location location)
    {
        if (location == null || string.IsNullOrWhiteSpace(location.LocationName))
            throw new InvalidFieldException("Cannot add location.Give required location name to add Location.");

        _unitOfWork.Locations.Add(location);        
        return location;
    }

    public async Task<Location?> GetLocationByIdAsync(int locationId)
    {
        if (locationId <= 0)
            throw new InvalidFieldException("Please provide location id.");

        Location? location = await _unitOfWork.Locations.GetLocationByIdAsync(locationId);
        if (location == null)
            throw new ResourceNotFoundException($"No Location found on location id {locationId}.");

        return location;
    }

    public async Task<List<string>> GetAllAsync()
    {
        List<Location> locations = await _unitOfWork.Locations.GetAllAsync();

        return locations
            .Select(l => l.LocationName)
            .Distinct()
            .ToList(); ;
    }

    public async Task<List<string>> GetLocationsAsync()
    {
        List<Location> locations = await _unitOfWork.Locations.GetAllAsync();
        if (locations.Count == 0)
            throw new ResourceNotFoundException("No Location Found.");

        return locations
            .Where(location => location.LocationName != "Other")
            .Select(l => l.LocationName)
            .Distinct()
            .ToList();
    }

    public async Task<Location?> GetLocationByDepartmentIdAsync(int departmentId)
    {
        if (departmentId <= 0)
            throw new InvalidFieldException("Please provide valid DepartmentId.");

        Location? location = await _unitOfWork.Locations.GetLocationByDepartmentIdAsync(departmentId);
        if (location == null)
            throw new ResourceNotFoundException($"No Location Found on Department Id {departmentId}");

        return location;
    }

    public async Task<int> GetLocationIdByNameAsync(string locationName)
    {
        if (string.IsNullOrWhiteSpace(locationName))
            throw new InvalidFieldException("Please provide valid location name.");

        int locationId = await _unitOfWork.Locations.GetLocationIdByNameAsync(locationName);
        if (locationId == 0)
            throw new ResourceNotFoundException($"LocationId not found with location name {locationName}");

        return locationId; 
    }
}

