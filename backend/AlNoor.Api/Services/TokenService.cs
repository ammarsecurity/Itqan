using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AlNoor.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace AlNoor.Api.Services;

public class TokenService
{
    private readonly IConfiguration _config;
    public TokenService(IConfiguration config) => _config = config;

    public string CreateStudentToken(Student s)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, s.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, s.Id.ToString()),
            new Claim(ClaimTypes.Name, s.FullName),
            new Claim("phone", s.Phone),
            new Claim(ClaimTypes.Role, "Student")
        };
        return Build(claims);
    }

    public string CreateAdminToken(Admin a)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, a.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, a.Id.ToString()),
            new Claim(ClaimTypes.Name, a.Name),
            new Claim(ClaimTypes.Role, "Admin")
        };
        return Build(claims);
    }

    private string Build(IEnumerable<Claim> claims)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var days = int.TryParse(_config["Jwt:ExpiryDays"], out var d) ? d : 30;
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(days),
            signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
