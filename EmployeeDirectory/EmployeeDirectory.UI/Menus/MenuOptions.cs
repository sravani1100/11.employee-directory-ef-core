namespace EmployeeDirectory.UI.Menus;

public static class MenuOptions
{
    public static void MainMenu()
    {
        Console.WriteLine("\nPlease Choose an option from below:");
        Console.WriteLine("1.Employee Management");
        Console.WriteLine("2.Role Management");
        Console.WriteLine("3.Exit");
        Console.Write("\nChoose an Option: ");
    }

    public static void EmployeeMenu()
    {
        Console.WriteLine("\nPlease Choose an option from below:");
        Console.WriteLine("1.Add Employee");
        Console.WriteLine("2.Display All");
        Console.WriteLine("3.Display One");
        Console.WriteLine("4.Edit Employee");
        Console.WriteLine("5.Delete Employee");
        Console.WriteLine("6.Go Back");
        Console.Write("\nChoose an Option: ");
    }

    public static void RoleMenu()
    {
        Console.WriteLine("\nPlease Choose an option from below:");
        Console.WriteLine("1.Add Role");
        Console.WriteLine("2.Display All");
        Console.WriteLine("3.Go Back");
        Console.Write("\nChoose an Option: ");
    }
}

