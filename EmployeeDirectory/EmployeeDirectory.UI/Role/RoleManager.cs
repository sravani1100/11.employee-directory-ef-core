using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.Common.Exceptions;
using EmployeeDirectory.UI.Enums.Roles;
using EmployeeDirectory.UI.Helper;
using EmployeeDirectory.UI.Validations;
using E = EmployeeDirectory.Common.Entities;
using R = EmployeeDirectory.Common.Entities;
using EmployeeDirectory.Common.Entities;

namespace EmployeeDirectory.UI.Role;

public class RoleManager
{

    private readonly IRoleService _roleService;
    private readonly IDepartmentService _departmentService;
    private readonly ILocationService _locationService;

    public RoleManager(IRoleService roleService,
        IDepartmentService departmentService,
        ILocationService locationService)
    {
        _roleService = roleService;
        _departmentService = departmentService;
        _locationService = locationService;
    }

    public async Task AddRoleAsync(E.Role role, Location location, Department department)
    {
        int step = 1;
        Console.WriteLine("\nPress '#' to go to previous step.");
        Console.WriteLine("Press '!' to exit.\n");
       
        while (step <= 4)
        {
            try
            {
                AddRoleFields addRole = (AddRoleFields)step;
                switch (addRole)
                {
                    case AddRoleFields.Location:
                        {
                            List<string> roleLocation = await _locationService.GetAllAsync();
                            string locationName = InputHelper.SelectFromList(roleLocation, "Location", true, true);
                            
                            if (InputHelper.IsHandleNavigation(locationName, ref step))
                            {
                                return;
                            }

                            if (locationName.Equals("Other"))
                            {
                                string locationInput = InputHelper.GetValidInput("Please Enter Location: ", InputValidation.ValidateName);
                                location.LocationName = locationInput.Trim();
                            }
                            else
                            {
                                location.LocationId = await _locationService.GetLocationIdByNameAsync(locationName.Trim()); 
                                location.LocationName = locationName.Trim();
                            } 
                                
                            step++;
                            break;
                        }

                    case AddRoleFields.Department:
                        {
                            List<string> departments = await _departmentService.GetAllAsync();
                            string departmentName = InputHelper.SelectFromList(departments, "Department", true, true);

                            if (InputHelper.IsHandleNavigation(departmentName, ref step))
                            {
                                break;
                            }

                            if (departmentName.Equals("Other", StringComparison.OrdinalIgnoreCase))
                            {
                                string newDepartment = InputHelper.GetValidInput("Please Enter Department Name: ", InputValidation.ValidateName);
                                department.DepartmentName = newDepartment;
                            }
                            else
                            {
                                department.DepartmentId = await _departmentService.GetDepartmentIdByNameAsync(departmentName);
                                department.DepartmentName = departmentName.Trim();

                                role.DepartmentId = department.DepartmentId;
                            }

                            step++;
                            break;
                        }

                    case AddRoleFields.RoleName:
                        {
                            List<string> existingRoles = await _roleService
                                .GetRolesByDepartmentAndLocationAsync(role.DepartmentId, location.LocationId);

                            Console.Write($"\nExisting roles: ");
                            foreach (var r in existingRoles)
                            {
                                Console.WriteLine($"\n-{r}");
                            }

                            while (true)
                            {
                                if (existingRoles.Count == 0)
                                {
                                    Console.WriteLine("N/A");
                                }

                                string roleName = InputHelper
                                    .GetValidInput("Enter new Role Name: ", InputValidation.ValidateName);

                                if (InputHelper.IsHandleNavigation(roleName, ref step))
                                    break;

                                bool isExists = await _roleService.IsRoleExistsAsync(role.DepartmentId, roleName);
                                if (isExists)
                                {
                                    Console.Write("\nRole Already Exists in this Department.\n");
                                    continue;
                                }

                                role.RoleName = roleName;
                                step++;
                                break;
                            }
                            break;
                        }

                    case AddRoleFields.Description:
                        {
                            Console.Write("Enter Description:");
                            string? description = Console.ReadLine();

                            if (description == null)
                                throw new InvalidFieldException("Field Cannot be null.");

                            if (InputHelper.IsHandleNavigation(description, ref step))
                                break;

                            role.Description = string.IsNullOrWhiteSpace(description) ? "N/A" : description;

                            if (InputHelper.IsConfirm("Are you sure you want to save?"))
                            {
                                await _roleService.AddRoleAsync(role, location, department);
                                Console.WriteLine($"{role.RoleName} added successfully.");

                                Console.WriteLine("\nPress any key to continue...");
                                Console.ReadKey();
                            }
                           
                            step++;
                            break;
                        }
                    default:
                        {
                            Console.WriteLine("Invalid Option.");
                            break;
                        }
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return;
            }

        }
    }

    public async Task DisplayRolesAsync()
    {
        try
        {
            List<R.Role> roles = await _roleService.GetAllRolesAsync();

            foreach (var r in roles)
            {
                Location? location = await _locationService.GetLocationByDepartmentIdAsync(r.DepartmentId);
                Department? department = await _departmentService.GetDepartmentByIdAsync(r.DepartmentId);

                Console.WriteLine($"\nName: {r.RoleName}");
                Console.WriteLine($"Department: {department?.DepartmentName}");
                Console.WriteLine($"Location: {location?.LocationName}");
                Console.WriteLine($"Description: {r.Description}\n");
                Console.WriteLine("---------------------------------\n---------------------------------");
            }
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        catch (ResourceNotFoundException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Something Went wrong");
            Console.WriteLine(ex.Message);
        }
    }
}

