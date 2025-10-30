using Employee_Management_System.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace Employee_Management_System.Authentication
{
    public class JwtProvider(IConfiguration _configuration) : IJwtProvider
    {
        public (string token, int expiresIn) GenerateJwtToken(ApplicationUser user, IEnumerable<string> roles)
        {
            Claim[] claims = [
                         new (JwtRegisteredClaimNames.Sub ,user.Id),
                         new (JwtRegisteredClaimNames.Email ,user.Email!),
                         new (JwtRegisteredClaimNames.GivenName ,user.FirstName),
                         new (JwtRegisteredClaimNames.FamilyName ,user.LastName),
                         new (JwtRegisteredClaimNames.Jti ,Guid.NewGuid().ToString()),
                         new (nameof(roles),JsonSerializer.Serialize(roles),JsonClaimValueTypes.JsonArray),
        ];

            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var expiresInMinutes = int.Parse(_configuration["Jwt:ExpiryMinutes"]!);


            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: signingCredentials
                );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return (tokenString, expiresInMinutes * 60); 
        }
    }
}

