using EmployeeDirectory.Common.Entities;

namespace EmployeeDirectory.Common.DTO.Employee;

public class EmployeeDTO
{
    public string EmployeeNumber { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;
    
    public string? RoleName { get; set; }
    
    public string? Department { get; set; }
    
    public string Location { get; set; } = string.Empty;
    
    public DateOnly JoiningDate { get; set; }
    
    public string? Manager { get; set; }
    
    public List<string> Projects { get; set; } = new List<string>();
}

