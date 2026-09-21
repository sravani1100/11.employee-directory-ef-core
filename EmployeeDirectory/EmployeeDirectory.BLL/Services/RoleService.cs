using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.Common.Entities;
using EmployeeDirectory.Common.Exceptions;
using EmployeeDirectory.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.BLL;

public class RoleService : IRoleService
{
    private readonly ILocationService _locationService;
    private readonly IDepartmentService _departmentService;
    private readonly IUnitOfWork _unitOfWork;
    public RoleService(ILocationService locationService,
        IDepartmentService departmentService,
        IUnitOfWork unitOfWork)
    {
        _departmentService = departmentService;
        _locationService = locationService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Role> AddRoleAsync(Role role, Location location, Department department)
    {
        if (role == null || location == null || department == null)
            throw new InvalidFieldException("Cannot add role. Give required details to add role");

        using var transaction = _unitOfWork.BeginTransaction(); 

        try
        {
            if (location.LocationId == 0)
                location = _locationService.AddLocation(location);

            if (department.DepartmentId == 0)
                department = _departmentService.AddDepartment(department);

            await _unitOfWork.SaveChangesAsync();

            role.DepartmentId = department.DepartmentId;
            role.Department = null;

            _unitOfWork.Roles.Add(role);

            if(!await _unitOfWork.LocationDepartments.IsExistsAsync(location.LocationId, department.DepartmentId))
            {
                var locationDepartment = new LocationDepartment
                {
                    DepartmentId = department.DepartmentId,
                    LocationId = location.LocationId
                };
                _unitOfWork.LocationDepartments.AddLocationDepartment(locationDepartment);
            }

            await _unitOfWork.SaveChangesAsync();

            transaction.Commit();
        }
        catch(DbUpdateException ex)
        {
            Console.WriteLine(ex.InnerException?.Message);
        }
        catch
        {
            transaction.Rollback();
            throw;
        }

        return role;
    }

    public async Task<List<Role>> GetAllRolesAsync()
    {
        List<Role> roles = await _unitOfWork.Roles.GetAllAsync();
        if (roles.Count == 0)
            throw new ResourceNotFoundException("No Role Found.");

        return roles;
    }

    public async Task<List<string>> GetRolesByDepartmentAndLocationAsync(int departmentId, int locationId)
    {
        List<LocationDepartment> locationDepartments = await _unitOfWork.LocationDepartments.GetAllAsync();

        bool isValid = locationDepartments
            .Any(ld => ld.DepartmentId == departmentId && ld.LocationId == locationId);
        if (!isValid)
            return new List<string>();

        List<Role> roles = await _unitOfWork.Roles.GetAllAsync();

        return roles
            .Where(r => r.DepartmentId == departmentId)
            .Select(r => r.RoleName)
            .Distinct()
            .ToList();
    }

    public async Task<Role?> GetRoleByEmployeeIdAsync(int employeeId)
    {
        if (employeeId <= 0)
            throw new InvalidFieldException("Please provide valid EmployeeID.");

        Role? role = await _unitOfWork.Roles.GetRoleByEmployeeIdAsync(employeeId);
        if (role == null)
            throw new ResourceNotFoundException($"No Role Found for Employee Id {employeeId}.");

        return role;
    }

    public async Task<int> GetRoleIdByNameAsync(string roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName))
            throw new InvalidFieldException("Please provide valid role name.");

        int roleId = await _unitOfWork.Roles.GetRoleIdByNameAsync(roleName);
        if (roleId == 0)
            throw new ResourceNotFoundException($"RoleId not found with role name {roleName}");

        return roleId; 
    }

    public async Task<bool> IsRoleExistsAsync(int departmentId, string roleName)
    {
        if (roleName == null)
            throw new ResourceNotFoundException("RoleName not found");

        return await _unitOfWork.Roles.IsRoleExistsAsync(departmentId, roleName);
    }
}

