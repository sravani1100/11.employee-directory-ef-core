using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.Common.Entities;
using EmployeeDirectory.Common.Exceptions;
using EmployeeDirectory.DAL.Interfaces;

namespace EmployeeDirectory.BLL.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IUnitOfWork _unitOfWork;
    public DepartmentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Department AddDepartment(Department department)
    {
        if (department == null|| string.IsNullOrWhiteSpace(department.DepartmentName))
            throw new InvalidFieldException("Cannot add Department. Give required department name to add.");
    
        _unitOfWork.Departments.Add(department);
        return department;
    }

    public async Task<List<string>> GetAllAsync()
    {
        List<Department> departments = await _unitOfWork.Departments.GetAllAsync();

        return departments
            .Select(d => d.DepartmentName)
            .Distinct()
            .ToList();
    }

    public async Task<Department?> GetDepartmentByIdAsync(int departmentId)
    {
        if (departmentId <= 0)
            throw new InvalidFieldException("Please provide valid department Id.");

        return await _unitOfWork.Departments.GetDepartmentByIdAsync(departmentId);
    }

    public async Task<List<string>> GetDepartmentsAsync()
    {
        List<Department> departments = await _unitOfWork.Departments.GetAllAsync();
        if (departments.Count == 0)
            throw new ResourceNotFoundException("No department found.");

        return departments
            .Where(department => department.DepartmentName != "Other")
            .Select(d => d.DepartmentName)
            .Distinct()
            .ToList();
    }

    public async Task<Department?> GetDepartmentByLocationIdAsync(int locationId)
    {
        if (locationId <= 0)
            throw new InvalidFieldException("Please provide valid locationId.");

        Department? department = await _unitOfWork.Departments.GetDepartmentByLocationIdAsync(locationId);
        if (department == null)
            throw new ResourceNotFoundException($"Department with Location Id {locationId}");

        return department;
    }

    public async Task<int> GetDepartmentIdByNameAsync(string departmentName)
    {
        if (string.IsNullOrWhiteSpace(departmentName))
            throw new InvalidFieldException("Please provide valid department name.");

        int departmentId = await _unitOfWork.Departments.GetDepartmentIdByNameAsync(departmentName);
        if (departmentId == 0)
            throw new ResourceNotFoundException($"DepartmentId not found with department name {departmentName}");

        return departmentId;
    }
}

