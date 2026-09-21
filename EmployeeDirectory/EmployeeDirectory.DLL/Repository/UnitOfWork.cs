using EmployeeDirectory.DAL.DBConnection.Helper;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.DAL.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace EmployeeDirectory.DAL.Repository;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context,
        IEmployeeRepository employeeRepository,
        IDepartmentRepository departmentRepository,
        ILocationRepository locationRepository,
        IRoleRepository roleRepository,
        IProjectRepository projectRepository,
        IEmployeeRoleRepository employeeRoleRepository,
        IEmployeeProjectRepository employeeProjectRepository,
        ILocationDepartmentRepository locationDepartmentRepository)
    {
        _context = context;

        Employees = employeeRepository;
        Departments = departmentRepository;
        Locations = locationRepository;
        Roles = roleRepository;
        Projects = projectRepository;
        EmployeeRoles = employeeRoleRepository;
        EmployeeProjects = employeeProjectRepository;
        LocationDepartments = locationDepartmentRepository;
    }

    public IEmployeeRepository Employees { get; }
    public IDepartmentRepository Departments { get; }

    public ILocationRepository Locations { get; }

    public IRoleRepository Roles { get; }

    public IProjectRepository Projects { get; }

    public IEmployeeRoleRepository EmployeeRoles { get; }

    public IEmployeeProjectRepository EmployeeProjects { get; }

    public ILocationDepartmentRepository LocationDepartments { get; }

    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public IDbContextTransaction BeginTransaction()
    {
        return _context.Database.BeginTransaction();
    }
}

