using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Teste.Services;

public class SecurityService
{
    private readonly IConfiguration _configuration;
    public SecurityService(IConfiguration configuration) {
        _configuration = configuration;
    }

    public string GenerateToken(List<Claim> claims)
    {
        var keyBytes = Encoding.UTF8.GetBytes(_configuration["SecretKey"]!);

        var credentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            expires: DateTime.UtcNow.AddDays(1),
            signingCredentials: credentials,
            claims : claims
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }
}