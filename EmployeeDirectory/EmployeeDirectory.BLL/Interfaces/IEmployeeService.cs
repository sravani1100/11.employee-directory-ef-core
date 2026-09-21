using EmployeeDirectory.Common.DTO.Employee;
using EmployeeDirectory.Common.Entities;

namespace EmployeeDirectory.BLL.Interfaces;

public interface IEmployeeService
{
    Task<Employee> AddEmployeeAsync(Employee employee, int roleId, int projectId);

    Task<Employee?> GetEmployeebyIdAsync(int? employeeId);

    Task<List<EmployeeDTO>> GetAllEmployeesAsync();

    Task<Employee> GetEmployeeByNumberAsync(string employeeNumber);

    Task<List<string>> GetAllManagersAsync();

    Task<Employee> UpdateEmployeeByNumberAsync(Employee updatedEmployee);
    
    Task DeleteEmployeeByNumberAsync(string employeeNumber);

    Task<bool> IsEmailExistsAsync(string email);

}

