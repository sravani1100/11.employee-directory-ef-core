using EmployeeDirectory.Common.Entities;
using EmployeeDirectory.DAL.DBConnection.Helper;
using EmployeeDirectory.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.DAL.Repository;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    public Employee Add(Employee employee)
    {
        _context.Employees.Add(employee);
        return employee;
    }

    public async Task<Employee?> GetEmployeeByIdAsync(int? employeeId)
    {
        return await _context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        return await _context.Employees
            .AsNoTracking()
            .OrderBy(e => e.FirstName)
            .ToListAsync();
    }

    public async Task<Employee?> GetEmployeeByNumberAsync(string employeeNumber)
    {
        return await _context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EmployeeNumber == employeeNumber);
    }

    public async Task<List<string>> GetAllManagersAsync()
    {
        return await _context.Employees
            .AsNoTracking()
            .Where(e => e.ManagerId == null)
            .Select(e => e.EmployeeId +" - "+ e.FirstName +" " +e.LastName)
            .ToListAsync();
    }

    public async Task<List<Employee>> GetEmployeeDetailsAsync()
    {
        return await _context.Employees
            .Include(e => e.Location)
            .Include(e => e.EmployeeRoles)
                .ThenInclude(er => er.Role)
                    .ThenInclude(r => r.Department)
            .Include(e => e.EmployeeProjects)
                .ThenInclude(ep => ep.Project)
            .Include(e => e.Manager)
            .AsNoTracking() 
            .ToListAsync();
    }

    public Employee Update(Employee updatedEmployee)
    {
        _context.Employees.Update(updatedEmployee);
        return updatedEmployee;
    }

    public bool Delete(string employeeNumber)
    {
        Employee? employee = _context.Employees
            .FirstOrDefault(e => e.EmployeeNumber == employeeNumber);

        if (employee == null)
            return false;

        _context.Employees.Remove(employee);
        return true;
    }

    public async Task<bool> IsEmailExistsAsync(string email)
    {
        return await _context.Employees.AnyAsync(e => e.Email == email);
    }
}

