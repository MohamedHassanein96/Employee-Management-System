namespace Employee_Management_System.Contracts.Auth
{
    public record AuthResponse(string Id, string? Email, string FirstName, string LastName, string Token, int ExpiresIn);
    
}
