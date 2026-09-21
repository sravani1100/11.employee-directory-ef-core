using EmployeeDirectory.Common.Exceptions;
using EmployeeDirectory.UI;
using EmployeeDirectory.UI.Menus;
using EmployeeDirectory.UI.Enums.Menu;

public class MainMenu
{
    private readonly EmployeeMenu _employeeMenu;
    private readonly RoleMenu _roleView;

    public MainMenu(EmployeeMenu employeeMenu, RoleMenu roleView)
    {
        _employeeMenu = employeeMenu;
        _roleView = roleView;
    }

    public async Task MainMenuItems()
    {
        bool isRunning = true;
        while (isRunning)
        {
            try
            {
                MenuOptions .MainMenu();
                string? choice = Console.ReadLine();

                if(string.IsNullOrWhiteSpace(choice))
                {
                    throw new InvalidFieldException("Invalid Option");
                }

                MainMenuOption option = (MainMenuOption)Enum.Parse(typeof(MainMenuOption), choice);

                switch (option)
                {
                    case MainMenuOption.EmployeeManagementMenu:
                        {
                            await _employeeMenu.ShowAsync();
                            break;
                        }
                    case MainMenuOption.RoleManagementMenu:
                        {
                            await _roleView.ShowAsync();
                            break;
                        }
                    case MainMenuOption.Exit:
                        {
                            Console.WriteLine("Thank you!");
                            isRunning = false;
                            break;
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
            catch
            {
                Console.WriteLine("Invalid Option.");
            }
            
        }

    }
}

