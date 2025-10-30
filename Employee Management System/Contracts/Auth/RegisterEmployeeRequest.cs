namespace Employee_Management_System.Contracts.Auth
{
    public record RegisterEmployeeRequest(string Email,string FirstName, string LastName ,string Password, string Role ,string WorkPhoneNumber);
    
}
