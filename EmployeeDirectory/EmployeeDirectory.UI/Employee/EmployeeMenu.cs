
using EmployeeDirectory.Common.Exceptions;
using EmployeeDirectory.UI.Employee;
using EmployeeDirectory.UI.Enums.Employee;
using EmployeeDirectory.UI.Menus;
using E = EmployeeDirectory.Common.Entities;

namespace EmployeeDirectory.UI;
public class EmployeeMenu
{
    private readonly EmployeeManager _employeeManager;

    public EmployeeMenu(EmployeeManager employeeManager)
    {
        this._employeeManager = employeeManager;
    }

    public async Task ShowAsync()
    {

        while (true)
        {
            try
            {
                MenuOptions.EmployeeMenu();
                bool mainMenu = true;
                string? choice = Console.ReadLine();

                if(string.IsNullOrWhiteSpace(choice))
                {
                    throw new InvalidFieldException("Invalid Option");
                }

                EmployeeMenuOptions option = (EmployeeMenuOptions)Enum.Parse(typeof(EmployeeMenuOptions), choice);

                E.Employee employee = new E.Employee();
                int roleId = 0;
                int projectId = 0;

                switch (option)
                {
                    case EmployeeMenuOptions.AddEmployee:
                        {
                            await _employeeManager.AddEmployeeAsync(employee, roleId, projectId);
                            break;
                        }

                    case EmployeeMenuOptions.DisplayAll:
                        {
                            await _employeeManager.DisplayEmployeesAsync();
                            break;
                        }

                    case EmployeeMenuOptions.DisplayOne:
                        {
                            await _employeeManager.ShowEmployeeDetailsAsync();
                            break;
                        }

                    case EmployeeMenuOptions.EditEmployee:
                        {
                            await _employeeManager.EditEmployeeAsync();
                            break;
                        }

                    case EmployeeMenuOptions.DeleteEmployee:
                        {
                            await _employeeManager.DeleteEmployeeAsync();
                            break;
                        }

                    case EmployeeMenuOptions.GoBacK:
                        {
                            mainMenu = false;
                            return;
                        }

                    default:
                        Console.WriteLine("Invalid Option");
                        break;
                }
            }
            catch(InvalidFieldException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch(Exception ex)
            {
                Console.WriteLine("Invalid option.");
            }
        }
    }
}
