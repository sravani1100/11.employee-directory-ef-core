using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.Common.Exceptions;
using E = EmployeeDirectory.Common.Entities;
using R = EmployeeDirectory.Common.Entities;
using EmployeeDirectory.UI.Enums.Employee;
using EmployeeDirectory.UI.Helper;
using EmployeeDirectory.UI.Validations;
using EmployeeDirectory.Common.Entities;
using EmployeeDirectory.Common.DTO.Employee;
using EmployeeDirectory.Common.Enums;

namespace EmployeeDirectory.UI.Employee;

public class EmployeeManager
{
    private readonly IEmployeeService _employeeService;
    private readonly IRoleService _roleService;
    private readonly ILocationService _locationService;
    private readonly IDepartmentService _departmentService;
    private readonly IProjectService _projectService;

    public EmployeeManager(IEmployeeService employeeService,
        IRoleService roleService,
        ILocationService locationService,
        IDepartmentService departmentService,
        IProjectService projectService)
    {
        _employeeService = employeeService;
        _roleService = roleService;
        _locationService = locationService;
        _departmentService = departmentService;
        _projectService = projectService;
    }

    public async Task AddEmployeeAsync(E.Employee employee, int roleId, int projectId)
    {
        int step = 1;
        int deptId = 0;
        Console.WriteLine("\nPress '#' to go to previous step.");
        Console.WriteLine("Press '!' to exit.\n");
        while (step <= 11)
        {
            try
            {
                AddEmployeeFields addOption = (AddEmployeeFields)step;
                switch (addOption)
                {
                    case AddEmployeeFields.FirstName:
                        {
                            string firstName = InputHelper.GetValidInput("Please Enter First Name* : ", InputValidation.ValidateName);

                            if (InputHelper.IsHandleNavigation(firstName, ref step))
                            {
                                return;
                            }

                            employee.FirstName = firstName;

                            step++;
                            break;
                        }
                    case AddEmployeeFields.Lastname:
                        {
                            string lastName = InputHelper.GetValidInput("Please Enter Last Name* : ", InputValidation.ValidateName);

                            if (InputHelper.IsHandleNavigation(lastName, ref step))
                            {
                                break;
                            }

                            employee.LastName = lastName;

                            step++;
                            break;
                        }
                    case AddEmployeeFields.DateOfBirth:
                        {
                            string dateOfBirth = InputHelper.GetValidDateInput("Enter Date of Birth(MM-DD-YYY): ", date => InputValidation.ValidateDate(date));

                            if (InputHelper.IsHandleNavigation(dateOfBirth, ref step))
                            {
                                break;
                            }

                            employee.DateOfBirth = string.IsNullOrWhiteSpace(dateOfBirth) ? null : DateTime.Parse(dateOfBirth);

                            step++;
                            break;
                        }
                    case AddEmployeeFields.Email:
                        {
                            string email = InputHelper.GetValidInput("Please Enter Email* : ", InputValidation.ValidateEmail);

                            if (InputHelper.IsHandleNavigation(email, ref step))
                            {
                                break;
                            }

                            bool isExists = await _employeeService.IsEmailExistsAsync(email);

                            if (isExists)
                            {
                                Console.WriteLine("\nEmail already exists. Please give another one.");
                                continue;
                            }

                            employee.Email = email;

                            step++;
                            break;
                        }
                    case AddEmployeeFields.Mobile:
                        {
                            string mobile = InputHelper.GetValidInput("Please Enter Mobile Number : ", InputValidation.ValidateMobileNo);

                            if (InputHelper.IsHandleNavigation(mobile, ref step))
                            {
                                break;
                            }

                            employee.MobileNumber = mobile;

                            step++;
                            break;
                        }

                    case AddEmployeeFields.JoiningDate:
                        {

                            string joiningDate = InputHelper.GetValidDateInput("Enter Joining Date(MM-DD-YYY): ", date => InputValidation.ValidateDate(date, true, employee.DateOfBirth));

                            if (InputHelper.IsHandleNavigation(joiningDate, ref step))
                            {
                                break;
                            }

                            employee.JoiningDate = DateTime.Parse(joiningDate);

                            step++;
                            break;
                        }

                    case AddEmployeeFields.Location:
                        {
                            string location = InputHelper.SelectFromList(await _locationService.GetLocationsAsync(), "Location", false, true);

                            if (InputHelper.IsHandleNavigation(location, ref step))
                            {
                                break;
                            }

                            int locationId = await _locationService.GetLocationIdByNameAsync(location);
                            employee.LocationId = locationId;

                            step++;
                            break;
                        }

                    case AddEmployeeFields.Department:
                        {
                            string department = InputHelper.SelectFromList(await _departmentService.GetDepartmentsAsync(), "Department", false, true);
                            if (InputHelper.IsHandleNavigation(department, ref step))
                            {
                                break;
                            }

                            int departmentId = await _departmentService.GetDepartmentIdByNameAsync(department);
                            deptId = departmentId;

                            step++;
                            break;
                        }

                    case AddEmployeeFields.JobTitle:
                        {
                            string roleName = InputHelper.SelectFromList(await _roleService
                                .GetRolesByDepartmentAndLocationAsync(deptId, employee.LocationId), "Role", false, true);

                            if (InputHelper.IsHandleNavigation(roleName, ref step))
                            {
                                break;
                            }

                            int role = await _roleService.GetRoleIdByNameAsync(roleName);
                            roleId = role;

                            step++;
                            break;
                        }

                    case AddEmployeeFields.Manager:
                        {
                            string managerNumber = await SelectEmployeeAsync("Manager");
                            if (string.IsNullOrWhiteSpace(managerNumber))
                            {
                                employee.ManagerId = null;
                                step++;
                                break;
                            }
                            if (InputHelper.IsHandleNavigation(managerNumber, ref step))
                            {
                                break;
                            }

                            E.Employee manager = await _employeeService.GetEmployeeByNumberAsync(managerNumber);
                            employee.ManagerId = manager.EmployeeId;
                            step++;
                            break;
                        }

                    case AddEmployeeFields.Project:
                        {
                            string projectName = InputHelper.SelectFromList(await _projectService.GetAllAsync(), "Project", false, true);
                            if (InputHelper.IsHandleNavigation(projectName, ref step))
                            {
                                break;
                            }

                            int project = await _projectService.GetProjectIdByNameAsync(projectName);
                            projectId = project;

                            if (InputHelper.IsConfirm("Are you sure you want to save?"))
                            {
                                await _employeeService.AddEmployeeAsync(employee, roleId, projectId);

                                Console.WriteLine("\nEmployee added successfully.");
                                Console.WriteLine("\nPress Any Key to Continue...");
                                Console.ReadKey();
                                return;
                            }
                            step++;
                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return;
            }
        }
    }

    public async Task ShowEmployeeDetailsAsync()
    {
        while (true)
        {
            try
            {
                string employeeNumber = await SelectEmployeeAsync("Employee Details");

                if (string.IsNullOrWhiteSpace(employeeNumber))
                {
                    return;
                }

                E.Employee employee = await _employeeService.GetEmployeeByNumberAsync(employeeNumber);
                E.Employee? manager = await _employeeService.GetEmployeebyIdAsync(employee.ManagerId);
                R.Role? role = await _roleService.GetRoleByEmployeeIdAsync(employee.EmployeeId);
                Project? project = await _projectService.GetProjectByEmployeeIdAsync(employee.EmployeeId);
                Department? department = await _departmentService.GetDepartmentByLocationIdAsync(employee.LocationId);
                Location? location = await _locationService.GetLocationByIdAsync(employee.LocationId);

                Console.WriteLine($"\nId          : {employee.EmployeeNumber}");
                Console.WriteLine($"Name        : {employee.FirstName} {employee.LastName}");
                Console.WriteLine($"Email       : {employee.Email}");

                if (employee.DateOfBirth.Equals(DateTime.MinValue) || employee.DateOfBirth == null)
                    Console.WriteLine($"DateOfBirth : N/A");
                else
                    Console.WriteLine($"DateOfBirth : {DateOnly.FromDateTime(employee.DateOfBirth.Value)}");

                Console.WriteLine($"MobileNo    : {employee.MobileNumber}");
                Console.WriteLine($"JoinDate    : {DateOnly.FromDateTime(employee.JoiningDate)}");
                Console.WriteLine($"JobTitle    : {role?.RoleName}");
                Console.WriteLine($"Manager     : {(manager != null ? $"{ manager.FirstName}{ manager.LastName}" : "N/A")}");
                Console.WriteLine($"Project     : {project?.ProjectName}");
                Console.WriteLine($"Department  : {department?.DepartmentName}");
                Console.WriteLine($"Location    : {location?.LocationName}");

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();

                break;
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

    public async Task DisplayEmployeesAsync()
    {
        try
        {
            List<EmployeeDTO> employees = await _employeeService.GetAllEmployeesAsync();

            foreach (var employee in employees)
            {
                Console.WriteLine($"\nId          : {employee.EmployeeNumber}");
                Console.WriteLine($"Name        : {employee.FullName}");
                Console.WriteLine($"Role        : {employee.RoleName}");
                Console.WriteLine($"Department  : {employee.Department}");
                Console.WriteLine($"Location    : {employee.Location}");
                Console.WriteLine($"JoinDate    : {employee.JoiningDate}");
                Console.WriteLine($"Manager     : {(employee.Manager != null ? employee.Manager : "N/A")}");
                Console.WriteLine($"Projects     : {string.Join(", ", employee.Projects)}");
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

    public async Task EditEmployeeAsync()
    {
        int deptId = 0;
        int roleId = 0;
        int projectId = 0;
        string employeeNumber = await SelectEmployeeAsync("Edit Employee");

        if (string.IsNullOrWhiteSpace(employeeNumber))
            return;

        try
        {
            E.Employee employee = await _employeeService.GetEmployeeByNumberAsync(employeeNumber);
            R.Role? role = await _roleService.GetRoleByEmployeeIdAsync(employee.EmployeeId);
            Project? project = await _projectService.GetProjectByEmployeeIdAsync(employee.EmployeeId);
            Department? department = await _departmentService.GetDepartmentByLocationIdAsync(employee.LocationId);

            E.Employee updatedEmployee = new E.Employee
            {
                EmployeeId = employee.EmployeeId,
                EmployeeNumber = employee.EmployeeNumber,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                DateOfBirth = employee.DateOfBirth,
                JoiningDate = employee.JoiningDate,
                LocationId = employee.LocationId,
                ManagerId = employee.ManagerId,
                MobileNumber = employee.MobileNumber,
                Status = employee.Status
            };

            bool isEdit = true;
            while (isEdit)
            {
                try
                {
                    Console.WriteLine("\n--Edit Employee---");
                    Console.WriteLine($"\n1. First Name   : {employee.FirstName}");
                    Console.WriteLine($"2. Last Name    : {employee.LastName}");
                    Console.WriteLine($"3. Date of Birth: {employee.DateOfBirth}");
                    Console.WriteLine($"4. Email        : {employee.Email}");
                    Console.WriteLine($"5. Mobile no    : {employee.MobileNumber}");
                    Console.WriteLine($"6. Join Date    : {employee.JoiningDate}");
                    Console.WriteLine($"7. Location     : {employee.LocationId}");
                    Console.WriteLine($"8. Department   : {department?.DepartmentName}");
                    Console.WriteLine($"9. JobTitle          : {role?.RoleName}");
                    Console.WriteLine($"10. Manager      : {employee.ManagerId}");
                    Console.WriteLine($"11. Project      : {project?.ProjectName}");
                    Console.WriteLine($"12.Status       : {employee.Status}");

                    Console.Write("\nChoose Field: ");
                    string? choice = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(choice))
                    {
                        throw new InvalidFieldException("Invalid Field, Please give valid field from above.");
                    }

                    UpdateEmployeeFields updateOption = (UpdateEmployeeFields)Enum.Parse(typeof(UpdateEmployeeFields), choice);

                    Console.WriteLine("\nPress '#' to go to Previous step.");
                    Console.Write("Press '!' to exit.\n");

                    switch (updateOption)
                    {
                        case UpdateEmployeeFields.FirstName:
                            {
                                string firstName = InputHelper.GetValidInput("Please Enter First Name: ", InputValidation.ValidateName);

                                if (InputHelper.IsHandleNavigation(firstName))
                                {
                                    return;
                                }

                                updatedEmployee.FirstName = firstName;
                                break;
                            }

                        case UpdateEmployeeFields.LastName:
                            {
                                string lastName = InputHelper.GetValidInput("Please Enter Last Name: ", InputValidation.ValidateName);

                                if (InputHelper.IsHandleNavigation(lastName))
                                {
                                    continue;
                                }

                                updatedEmployee.LastName = lastName;
                                break;
                            }

                        case UpdateEmployeeFields.DateOfBirth:
                            {
                                string dateOfBirth = InputHelper.GetValidDateInput("Enter Date of Birth(MM-DD-YYY): ", date => InputValidation.ValidateDate(date));

                                if (InputHelper.IsHandleNavigation(dateOfBirth))
                                {
                                    break;
                                }

                                updatedEmployee.DateOfBirth = string.IsNullOrWhiteSpace(dateOfBirth) ? null : DateTime.Parse(dateOfBirth);
                                break;
                            }

                        case UpdateEmployeeFields.Email:
                            {
                                string email = InputHelper.GetValidInput("Please Enter Email: ", InputValidation.ValidateEmail);

                                if (InputHelper.IsHandleNavigation(email))
                                {
                                    continue;
                                }

                                updatedEmployee.Email = email;
                                break;
                            }

                        case UpdateEmployeeFields.MobileNo:
                            {
                                string mobile = InputHelper.GetValidInput("Please Enter Mobile Number: ", InputValidation.ValidateMobileNo);

                                if (InputHelper.IsHandleNavigation(mobile))
                                {
                                    continue;
                                }

                                updatedEmployee.MobileNumber = mobile;
                                break;
                            }

                        case UpdateEmployeeFields.JoiningDate:
                            {
                                string joiningDate = InputHelper.GetValidDateInput("Enter Joining Date(MM-DD-YYY): ", date => InputValidation.ValidateDate(date, true, updatedEmployee.DateOfBirth));

                                if (InputHelper.IsHandleNavigation(joiningDate))
                                {
                                    break;
                                }

                                updatedEmployee.JoiningDate = DateTime.Parse(joiningDate);
                                break;
                            }

                        case UpdateEmployeeFields.Location:
                            {
                                string location = InputHelper.SelectFromList(await _locationService.GetLocationsAsync(), "Location", false, true);

                                if (InputHelper.IsHandleNavigation(location))
                                {
                                    continue;
                                }

                                int locationId = await _locationService.GetLocationIdByNameAsync(location);
                                updatedEmployee.LocationId = locationId;

                                break;
                            }

                        case UpdateEmployeeFields.Department:
                            {
                                List<string> departments = await _departmentService.GetDepartmentsAsync();

                                string selectedDepartment = InputHelper.SelectFromList(departments, "Department", false, true);

                                if (InputHelper.IsHandleNavigation(selectedDepartment))
                                {
                                    continue;
                                }

                                int departmentId = await _departmentService.GetDepartmentIdByNameAsync(selectedDepartment);
                                deptId = departmentId;
                                break;
                            }

                        case UpdateEmployeeFields.JobTitle:
                            {
                                List<string> roles = await _roleService.GetRolesByDepartmentAndLocationAsync(department.DepartmentId, employee.LocationId);

                                string selectedRole = InputHelper.SelectFromList(roles, "Job Title", false, true);

                                if (InputHelper.IsHandleNavigation(selectedRole))
                                {
                                    continue;
                                }

                                int updatRoleId = await _roleService.GetRoleIdByNameAsync(selectedRole);
                                roleId = updatRoleId;

                                break;
                            }

                        case UpdateEmployeeFields.Manager:
                            {
                                string managerNumber = await SelectEmployeeAsync("Manager");
                                if (string.IsNullOrWhiteSpace(managerNumber))
                                {
                                    updatedEmployee.ManagerId = null;
                                    break;
                                }

                                if (InputHelper.IsHandleNavigation(managerNumber))
                                {
                                    break;
                                }

                                E.Employee manager = await _employeeService.GetEmployeeByNumberAsync(managerNumber);
                                updatedEmployee.ManagerId = manager.EmployeeId;
                                break;
                            }

                        case UpdateEmployeeFields.Project:
                            {
                                string selectedProject = InputHelper.SelectFromList(await _projectService.GetAllAsync(), "Projects", false, true);

                                if (InputHelper.IsHandleNavigation(selectedProject))
                                {
                                    continue;
                                }

                                int updateProjectId = await _projectService.GetProjectIdByNameAsync(selectedProject);
                                projectId = updateProjectId;

                                break;
                            }
                        case UpdateEmployeeFields.Status:
                            {
                                updatedEmployee.Status = InputHelper.SelectFormEnum<Status>("Select Status: ");
                                break;
                            }

                        default:
                            Console.WriteLine("Invalid Option");
                            break;
                    }

                    if (InputHelper.IsConfirm("Are you sure you want to save?"))
                    {
                        employee.FirstName = updatedEmployee.FirstName;
                        employee.LastName = updatedEmployee.LastName;
                        employee.Email = updatedEmployee.Email;
                        employee.DateOfBirth = updatedEmployee.DateOfBirth;
                        employee.JoiningDate = updatedEmployee.JoiningDate;
                        employee.MobileNumber = updatedEmployee.MobileNumber;
                        project?.ProjectName = project.ProjectName;
                        employee.ManagerId = updatedEmployee.ManagerId;
                        role?.RoleName = role.RoleName;
                        employee.LocationId = updatedEmployee.LocationId;
                        department?.DepartmentName = department.DepartmentName;

                        await _employeeService.UpdateEmployeeByNumberAsync(employee);

                        Console.WriteLine("Employee Updated Successfully.");
                        isEdit = false;
                    }
                }
                catch (InvalidFieldException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (ResourceNotFoundException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    break;
                }

            }

        }
        catch (InvalidFieldException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (ResourceNotFoundException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }

    public async Task DeleteEmployeeAsync()
    {
        while (true)
        {
            try
            {
                Console.WriteLine("\nPress '#' to go to previous step.");

                string employeeNumber = await SelectEmployeeAsync("Delete");

                if (string.IsNullOrWhiteSpace(employeeNumber))
                {
                    return;
                }

                if (employeeNumber.Equals("#"))
                {
                    return;
                }


                if (InputHelper.IsConfirm("Are you sure you want to delete. This Action cannot be undone."))
                {
                    await _employeeService.DeleteEmployeeByNumberAsync(employeeNumber);
                    Console.WriteLine("Employee Deleted Successfully.");
                }
                else
                {
                    continue;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                break;
            }
            catch (InvalidFieldException ex)
            {
                Console.WriteLine(ex.Message);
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


    private async Task<string> SelectEmployeeAsync(string message)
    {
        try
        {
            List<EmployeeDTO> employees = await _employeeService.GetAllEmployeesAsync();

            if (employees.Count == 0)
            {
                throw new ResourceNotFoundException("No Employee Found");
            }

            Console.WriteLine("\nAvailable Employees:\n Employee Number    -     Name");

            foreach (var employee in employees)
            {
                Console.WriteLine($"{employee.EmployeeNumber}  - {employee.FullName}");
            }

            Console.Write("\nEnter Employee Number: ");

            string? employeeNumber = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(employeeNumber))
            {
                if (message == "Manager")
                    return string.Empty;
                throw new InvalidFieldException("Employee Number cannot be empty.");
            }


            if (employeeNumber.Equals("#"))
            {
                return string.Empty;
            }

            return employeeNumber;
        }
        catch (InvalidFieldException ex)
        {
            Console.WriteLine(ex.Message);
            return string.Empty;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return string.Empty;
        }

    }
}

