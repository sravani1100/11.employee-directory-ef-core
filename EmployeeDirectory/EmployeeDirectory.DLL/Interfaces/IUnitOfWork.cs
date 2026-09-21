using EmployeeDirectory.DAL.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace EmployeeDirectory.DAL.Interfaces;

public interface IUnitOfWork
{
    IEmployeeRepository Employees { get; }

    IDepartmentRepository Departments { get; }

    ILocationRepository Locations { get; }

    IRoleRepository Roles { get; }

    IProjectRepository Projects { get; }

    IEmployeeRoleRepository EmployeeRoles { get; }

    IEmployeeProjectRepository EmployeeProjects { get; }

    ILocationDepartmentRepository LocationDepartments { get; }

    Task<int> SaveChangesAsync();

    IDbContextTransaction BeginTransaction();
}

