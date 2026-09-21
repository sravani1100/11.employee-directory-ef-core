using EmployeeDirectory.Common.Entities;

namespace EmployeeDirectory.DAL.Interfaces;

public interface IEmployeeRepository
{
    Employee Add(Employee employee);

    Task<Employee?> GetEmployeeByIdAsync(int? employeeId);

    Task<List<Employee>> GetAllAsync();

    Task<List<Employee>> GetEmployeeDetailsAsync();

    Task<Employee?> GetEmployeeByNumberAsync(string employeeNumber);

    Task<List<string>> GetAllManagersAsync();
    
    Employee Update(Employee updatedEmployee);
    
    bool Delete(string employeeNumber);

    Task<bool> IsEmailExistsAsync(string email);
}
