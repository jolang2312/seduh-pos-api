using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SeduhPos.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SeduhPos.Controllers
{
    [Route("api")]
    [ApiController]
    public class AuthController(CashierDbContext _context) : Controller
    {
        [HttpPost("auth")]
        public IActionResult SignIn([FromBody] LoginDto login)
        {
            if (string.IsNullOrWhiteSpace(login.Email) || string.IsNullOrWhiteSpace(login.Password))
            {
                return BadRequest(new { message = "Email and password are required", data = (object)null });
            }

            var passwordHash = HashPassword(login.Password);
            var user = _context.Users.FirstOrDefault(u => u.Email == login.Email && u.PasswordHash == passwordHash && u.IsActive);

            if (user == null)
            {
                return Unauthorized(new { message = "Email or password is wrong", data = (object)null });
            }

            var token = GenerateToken(user);

            return Ok(new
            {
                message = "Success",
                data = new
                {
                    token = token,
                    user = new
                    {
                        id = user.Id,
                        fullName = user.FullName,
                        email = user.Email,
                        phoneNumber = user.PhoneNumber,
                        role = user.Role,
                        outlet = user.Outlet,
                        profilePicture = user.ProfilePicture
                    }
                }
            });
        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult GetMe(int userId1)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            //if (userIdStr.tryParse(userIdStr, out var userId))
            //{
            //    return Unauthorized(new { message = "Unauthorized", data = (object)null });
            //}

            var user = _context.Users.FirstOrDefault(u => u.Id == userId1);
            if (user == null)
            {
                return Unauthorized(new { message = "Unauthorized", data = (object)null });
            }

            return Ok(new
            {
                message = "Success",
                data = new
                {
                    id = user.Id,
                    fullName = user.FullName,
                    email = user.Email,
                    phoneNumber = user.PhoneNumber,
                    role = user.Role,
                    outlet = user.Outlet,
                    profilePicture = user.ProfilePicture
                }
            });
        }

        private string GenerateToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("YOUR_JWT_SECRET_KEY"));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddDays(1);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                claims: claims,
                expires: expires,
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string HashPassword(string password)
        {
            var hashedBytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(hashedBytes);
        }
    }

    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}