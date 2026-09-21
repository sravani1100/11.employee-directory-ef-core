using EmployeeDirectory.Common.Exceptions;
using System.Text.RegularExpressions;

namespace EmployeeDirectory.UI.Validations;

public static class InputValidation
{
    public static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidFieldException("\nName cannot be Empty.\n");

        if (name.Count(c => c == ' ') > 1)
            throw new InvalidFieldException("\nOnly one space allowed.\n");

        if (!Regex.IsMatch(name, @"^[A-Za-z ]+$"))
            throw new InvalidFieldException("\nOnly alphabets are allowed.\n");
        
        if (name.Length > 20)
            throw new InvalidFieldException("\nName should contain maximum 20 characters.\n");

        return name;
    }

    public static string ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidFieldException("\nEmail cannot be Empty.\n");

        if (!Regex.IsMatch(email, @"^[A-Za-z0-9._ %+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$"))
            throw new InvalidFieldException("\nInvalid email format\n");

        return email;
    }

    public static string ValidateMobileNo(string mobileNum)
    {
        if (string.IsNullOrWhiteSpace(mobileNum))
            return "N/A";
        if (!Regex.IsMatch(mobileNum, @"^\d+$"))
            throw new InvalidFieldException("\nMobile Number must contain only digits.\n");

        if (mobileNum.Length != 10)
            throw new InvalidFieldException("\nMobile Number must be 10 digits.\n");

        if (!Regex.IsMatch(mobileNum, @"^[6-9]"))
            throw new InvalidFieldException("\nMobile Number must start with 6, 7, 8,  or 9.\n");

        return mobileNum;
    }

    public static DateTime? ValidateDate(string? date, bool isRequired = false, DateTime? dateOfBirth = null)
    {
        if (string.IsNullOrWhiteSpace(date))
        {
            if (isRequired)
                throw new InvalidFieldException("\nDate Cannot be Empty.\n");
            return null;
        }

        if (!DateTime.TryParse(date, out DateTime parsedDate))
            throw new InvalidFieldException("\nInvalid Date Format\n");

        if(dateOfBirth != null && parsedDate <= dateOfBirth)
            throw new InvalidFieldException("\nJoining Date must be greater than Date of birth.\n");
        
        return parsedDate;
    }
}

