using EmployeeDirectory.BLL;
using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.BLL.Services;
using EmployeeDirectory.DAL.DBConnection.Helper;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.DAL.Repositories;
using EmployeeDirectory.DAL.Repository;
using EmployeeDirectory.UI;
using EmployeeDirectory.UI.Employee;
using EmployeeDirectory.UI.Role;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


IConfiguration configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();
    
IServiceCollection services = new ServiceCollection();

services.AddDbContext<AppDbContext>(options => 
        options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

//Repositories
services.AddScoped<IEmployeeRepository, EmployeeRepository>();
services.AddScoped<IRoleRepository, RoleRepository>();

services.AddScoped<ILocationRepository, LocationRepository>();
services.AddScoped<IProjectRepository, ProjectRepository>();
services.AddScoped<IDepartmentRepository, DepartmentRepository>();

services.AddScoped<IEmployeeProjectRepository, EmployeeProjectRepository>();
services.AddScoped<IEmployeeRoleRepository, EmployeeRoleRepository>();
services.AddScoped<ILocationDepartmentRepository, LocationDepartmentRepository>();

services.AddScoped<IUnitOfWork, UnitOfWork>();

//services
services.AddTransient<IEmployeeService, EmployeeService>();
services.AddTransient<IRoleService, RoleService>();
services.AddTransient<ILocationService, LocationService>();
services.AddTransient<IDepartmentService, DepartmentService>();
services.AddTransient<IProjectService, ProjectService>();

//views
services.AddTransient<MainMenu>();

services.AddTransient<EmployeeMenu>();
services.AddTransient<EmployeeManager>();

services.AddTransient<RoleMenu>();
services.AddTransient<RoleManager>();


//Build Container
ServiceProvider serviceProvider = services.BuildServiceProvider();

//MainMenu
MainMenu mainMenu = serviceProvider.GetRequiredService<MainMenu>();

await mainMenu.MainMenuItems();


