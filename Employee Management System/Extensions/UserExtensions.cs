using System.Security.Claims;

namespace Employee_Management_System.Extensions
{
    public static class UserExtensions
    {
        public static string GetUserId(this ClaimsPrincipal claims )
        {
            return claims.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
        }
        public static string GetUserRole(this ClaimsPrincipal claims)
        {
            return claims.FindFirst(ClaimTypes.Role)?.Value!; 
        }
        public static string GetUserEmail(this ClaimsPrincipal claims)
        {
            return claims.FindFirst(ClaimTypes.Email)?.Value!; 
        }
    }
}
