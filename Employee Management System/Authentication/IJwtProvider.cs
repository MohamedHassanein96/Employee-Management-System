using Employee_Management_System.Entities;

namespace Employee_Management_System.Authentication
{
    public interface IJwtProvider
    {
        (string token, int expiresIn) GenerateJwtToken(ApplicationUser user, IEnumerable<string> roles);
    }
}
