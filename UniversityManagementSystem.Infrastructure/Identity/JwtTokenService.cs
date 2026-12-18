using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using UniversityManagementSystem.Application.Interfaces;

namespace UniversityManagementSystem.Infrastructure.Identity
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly IConfiguration _config;

        public JwtTokenService(IConfiguration config)
        {
            _config = config;
        }

        public string GenerateToken(
            string userId,
            string email,
            IList<string> roles,
            Guid? departmentId,
            Guid? studentId,
            Guid? lecturerId,
            bool mustChangePassword)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Email, email)
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            if (departmentId.HasValue)
            {
                claims.Add(new Claim("departmentId", departmentId.Value.ToString()));
            }

            if (studentId.HasValue)
            {
                claims.Add(new Claim("studentId", studentId.Value.ToString()));
            }

            if (lecturerId.HasValue)
            {
                claims.Add(new Claim("lecturerId", lecturerId.Value.ToString()));
            }

            if (mustChangePassword)
            {
                claims.Add(new Claim("mustChangePassword", "true"));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    int.Parse(_config["Jwt:ExpiryMinutes"]!)),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}