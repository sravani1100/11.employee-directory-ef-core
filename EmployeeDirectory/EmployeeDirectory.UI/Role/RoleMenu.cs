using E = EmployeeDirectory.Common.Entities;
using EmployeeDirectory.Common.Exceptions;
using EmployeeDirectory.UI.Enums.Roles;
using EmployeeDirectory.UI.Role;
using EmployeeDirectory.UI.Menus;
using EmployeeDirectory.Common.Entities;

namespace EmployeeDirectory.UI;
public class RoleMenu
{
    private readonly RoleManager _roleManager;

    public RoleMenu(RoleManager roleManager)
    {
        this._roleManager = roleManager;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            try
            {
                MenuOptions .RoleMenu();
                bool isMainMenu = true;

                string? choice = Console.ReadLine();

                if (choice == null)
                {
                    throw new InvalidFieldException("Invalid Option.");
                }

                RoleMenuOptions option = (RoleMenuOptions)Enum.Parse(typeof(RoleMenuOptions), choice);

                E.Role role = new E.Role();
                Location location = new Location();
                Department department = new Department();

                switch (option)
                {
                    case RoleMenuOptions.AddRole:
                        {
                            await _roleManager.AddRoleAsync(role, location, department);
                            break;
                        }

                    case RoleMenuOptions.DisplayAll:
                        {
                            await _roleManager.DisplayRolesAsync();
                            break;
                        }

                    case RoleMenuOptions.GoBack:
                        {
                            isMainMenu = false;
                            return;
                        }
                    default:
                        Console.WriteLine("Invalid Option");
                        break;
                }
            }
            catch
            {
                Console.WriteLine("Invalid Option.");
            }
        }

    }
}

