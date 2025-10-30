namespace Employee_Management_System.Contracts.Employee
{
    public record EmployeeRequest(string FirstName, string LastName, string Email, string? PhoneNumber);
    
}
