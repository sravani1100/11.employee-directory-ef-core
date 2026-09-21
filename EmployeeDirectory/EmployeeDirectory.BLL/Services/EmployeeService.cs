using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.Common.DTO.Employee;
using EmployeeDirectory.Common.Entities;
using EmployeeDirectory.Common.Exceptions;
using EmployeeDirectory.DAL.Interfaces;

namespace EmployeeDirectory.BLL;

public class EmployeeService : IEmployeeService
{
    private readonly IUnitOfWork _unitOfWork;
    public EmployeeService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Employee> AddEmployeeAsync(Employee employee, int roleId, int projectId)
    {
        if (employee == null || roleId <= 0 || projectId <= 0)
            throw new InvalidFieldException("Cannot add employee. Give required details to add employee.");

        using var transaction = _unitOfWork.BeginTransaction();

        try
        {
            employee.EmployeeNumber = await GenerateEmployeeNumberAsync();
            employee = _unitOfWork.Employees.Add(employee);

            await _unitOfWork.SaveChangesAsync();

            if(!await _unitOfWork.EmployeeRoles.IsExistsAsync(employee.EmployeeId, roleId))
            {
                var employeeRole = new EmployeeRole
                {
                    EmployeeId = employee.EmployeeId,
                    RoleId = roleId
                };
                _unitOfWork.EmployeeRoles.AddEmployeeRole(employeeRole);
            }

            if (!await _unitOfWork.EmployeeProjects.IsExistsAsync(employee.EmployeeId, projectId))
            {
                var employeeProject = new EmployeeProject
                {
                    EmployeeId = employee.EmployeeId,
                    ProjectId = projectId
                };
                _unitOfWork.EmployeeProjects.AddEmployeeProject(employeeProject);

            }
            await _unitOfWork.SaveChangesAsync();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }

        return employee;
    }

    public async Task<Employee?> GetEmployeebyIdAsync(int? employeeId)
    {
        if (employeeId <= 0)
            throw new InvalidFieldException("Please provide vaid employee id.");

        return await _unitOfWork.Employees.GetEmployeeByIdAsync(employeeId); ;
    }

    public async Task<List<EmployeeDTO>> GetAllEmployeesAsync()
    {
        List<Employee> employees = await _unitOfWork.Employees.GetEmployeeDetailsAsync();
        if (employees.Count == 0)
            throw new ResourceNotFoundException("No Employee Found.");

        return employees.Select(e => new EmployeeDTO
        {
            EmployeeNumber = e.EmployeeNumber,
            FullName = $"{e.FirstName} {e.LastName}",
            RoleName = e.EmployeeRoles
                                .Select(er => er.Role?.RoleName)
                                .FirstOrDefault(),
            Department = e.EmployeeRoles
                                .Select(er => er.Role?.Department?.DepartmentName)
                                .FirstOrDefault(),
            Location = e.Location.LocationName,
            JoiningDate = DateOnly.FromDateTime(e.JoiningDate),
            Manager = e.Manager == null
                            ? string.Empty
                            : $"{e.Manager.FirstName} {e.Manager.LastName}",
            Projects = e.EmployeeProjects
                                .Select(ep => ep.Project.ProjectName)
                                .ToList()
        }).ToList();
    }

    public async Task<Employee> GetEmployeeByNumberAsync(string employeeNumber)
    {
        if (string.IsNullOrWhiteSpace(employeeNumber))
            throw new InvalidFieldException("Invalid Employee Number. Please provide valid Employee number.");

        Employee? employee = await _unitOfWork.Employees.GetEmployeeByNumberAsync(employeeNumber);
        if (employee == null)
            throw new ResourceNotFoundException("Employee Not Found.");

        return employee;
    }

    public async Task<List<string>> GetAllManagersAsync()
    {
        List<string> employees = await _unitOfWork.Employees.GetAllManagersAsync();
        return employees;
    }

    public async Task<Employee> UpdateEmployeeByNumberAsync(Employee updatedEmployee)
    {
        if (updatedEmployee == null)
            throw new InvalidFieldException("Invalid Employee Details. Please provide valid data.");

        Employee? employee = await _unitOfWork.Employees.GetEmployeeByNumberAsync(updatedEmployee.EmployeeNumber);
        if (employee == null)
            throw new ResourceNotFoundException("Employee Not Found.");

        employee.FirstName = updatedEmployee.FirstName;
        employee.LastName = updatedEmployee.LastName;
        employee.Email = updatedEmployee.Email;
        employee.MobileNumber = updatedEmployee.MobileNumber;
        employee.DateOfBirth = updatedEmployee.DateOfBirth;
        employee.JoiningDate = updatedEmployee.JoiningDate;
        employee.LocationId = updatedEmployee.LocationId;
        employee.ManagerId = updatedEmployee.ManagerId;

        _unitOfWork.Employees.Update(employee);
        await _unitOfWork.SaveChangesAsync();

        return employee;
    }

    public async Task DeleteEmployeeByNumberAsync(string employeeNumber)
    {
        if (string.IsNullOrWhiteSpace(employeeNumber))
            throw new InvalidFieldException("Invalid Employee Number. Please Provide Valid Employee Number.");

        if (_unitOfWork.Employees.Delete(employeeNumber))
            await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> IsEmailExistsAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidFieldException("Missing email id.Please provide email id.");

        return await _unitOfWork.Employees.IsEmailExistsAsync(email);
    }

    private async Task<string> GenerateEmployeeNumberAsync()
    {
        List<Employee> employees = await _unitOfWork.Employees.GetAllAsync();

        while (true)
        {
            var guid = Guid.NewGuid();
            int hash = Math.Abs(guid.GetHashCode());
            int number = hash % 10000;

            string newId = $"TZ{number:D4}";
            if (!employees.Any(e => e.EmployeeNumber == newId))
            {
                return newId;
            }
        }
    }
}
