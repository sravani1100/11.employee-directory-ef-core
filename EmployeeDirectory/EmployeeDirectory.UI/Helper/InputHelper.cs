using EmployeeDirectory.Common.Exceptions;

namespace EmployeeDirectory.UI.Helper;

public static class InputHelper
{
    public static string SelectFromList(List<string> options, string title, bool isRequiredOtherOption, bool isRequired)
    {
        int count = options.Count();

        Console.WriteLine($"Select {title}");

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"{i + 1} - {options[i]}");
        }

        int maxOption = options.Count();
        if (isRequiredOtherOption)
        {
            maxOption++;
            Console.WriteLine($"{maxOption} - Other");
        }

        while (true)
        {
            try
            {
                if (title.Equals("Project"))
                {
                    Console.Write("\nChoose Option: ");
                }
                else
                    Console.Write("\nChoose Option*: ");

                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    if (!isRequired)
                        return string.Empty;

                    throw new InvalidFieldException("Invalid input. Please choose valid option.");
                }

                switch (input)
                {
                    case "#":
                    case "!":
                        {
                            return input;
                        }
                    default:
                        {
                            if (!int.TryParse(input, out int choice))
                            {
                                Console.WriteLine("Invalid Input.Try Again.");
                                continue;
                            }

                            if (choice < 1 || choice > maxOption)
                            {
                                Console.WriteLine("Invalid Choice.");
                                continue;
                            }

                            if(isRequiredOtherOption && choice == maxOption)
                                return "Other";

                            return options[choice - 1];
                        }
                }
            }
            catch
            {
                Console.WriteLine("Invalid input. Try Again.");
            }
        }
    }

    public static T SelectFormEnum<T>(string message)  where T : Enum
    {
        foreach (var value in Enum.GetValues(typeof(T)))
        {
            Console.WriteLine($"{(int)value}. {value}");
        }

        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int selectedValue) &&
                Enum.IsDefined(typeof(T), selectedValue))
            {
                return (T)(object)selectedValue;
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
            }
        }
    }
    public static string GetValidInput(string message, Func<string, string> validator)
    {
        while (true)
        {
            try
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (input == null)
                {
                    throw new InvalidFieldException($"Please provide valid {message}");
                }

                if (input == "#" || input == "!")
                    return input;

                return validator(input);
            }
            catch (InvalidFieldException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    public static string GetValidDateInput(string message, Func<string?, DateTime?> validator)
    {
        while (true)
        {
            try
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (input == "#" || input == "!")
                {
                    return input;
                }

                DateTime? validatedDate = validator(input);

                return validatedDate?.ToString() ?? " ";
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    public static bool IsConfirm(string message)
    {
        while (true)
        {
            Console.WriteLine($"\n{message}(Y/N)");

            string? choice = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(choice))
            {
                Console.WriteLine("Cannot be empty. Please Enter Y or N.");
                continue;
            }

            if(choice.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if(choice.Equals("N", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            Console.WriteLine("Please Enter Y or N.");
        }
    }
    public static bool IsHandleNavigation(string input, ref int step)
    {
        switch (input)
        {
            case "#":
                {
                    step--;
                    return true;
                }

            case "!":
                {
                    if (IsConfirm("Are you sure you want to exit?"))
                    {
                        throw new Exception("Operation Cancelled");
                    }
                    return true;
                }
        }
        return false;
    }

    public static bool IsHandleNavigation(string input)
    {
        switch (input)
        {
            case "#":
                {
                    return true;
                }
            case "!":
                {
                    if (IsConfirm("Are you sure you want to exit?"))
                    {
                        throw new Exception("Operation Cancelled");
                    }
                    return true;
                }
        }
        return false;
    }

}

