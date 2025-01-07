using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using CRUD.Models;
using CRUD.Service;
using CRUD.DTO;


namespace CRUD.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly FPTULibContext _context;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public AccountController(FPTULibContext context, IConfiguration configuration, IEmailService emailService)
        {
            _context = context;
            _configuration = configuration;
            _emailService = emailService; 
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == loginRequest.Username);

            if (user == null || user.PasswordHash != loginRequest.Password)
            {
                return Unauthorized("Invalid credentials.");
            }

            if (user.Status?.ToLower() == "banned")
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { Message = "Your account has been banned. Please contact support." });
            }


            var token = GenerateJwtToken(user.Username, user.Role.RoleName);
            return Ok(new { Token = token, UserId = user.UserId, RoleId = user.RoleId ,RoleName = user.Role.RoleName });
        }

        private string GenerateJwtToken(string username, string roleName)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
        new Claim(JwtRegisteredClaimNames.Sub, username),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim("role", roleName) // Use a custom claim name "role"
    };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(double.Parse(jwtSettings["ExpirationInMinutes"])),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                return BadRequest(new { message = "Email is required." });
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }

            // Generate reset token and update user
            user.PasswordResetToken = Guid.NewGuid().ToString(); // Use a unique token
            user.TokenExpiry = DateTime.UtcNow.AddHours(1); // Token valid for 1 hour
            await _context.SaveChangesAsync();

            // Map User to UserDTO
            var userDto = new UserDTO
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                RoleName = user.Role?.RoleName,
                Status = user.Status
            };

            // Send email
            var resetLink = $"Here's your token={user.PasswordResetToken}";
            var emailBody = $"Hi {userDto.FullName},\n\nCopy the token below to reset your password :\n{resetLink}\n\nThis link is valid for 1 hour.";

            await _emailService.SendEmailAsync(userDto.Email, "Password Reset Request", emailBody);

            return Ok(new { message = "Password reset link has been sent to your email." });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Token) || string.IsNullOrWhiteSpace(request.NewPassword))
            {
                return BadRequest(new { message = "Token and new password are required." });
            }

            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.PasswordResetToken == request.Token && u.TokenExpiry > DateTime.UtcNow);

            if (user == null)
            {
                return BadRequest(new { message = "Invalid or expired token." });
            }

            // Update the password and clear the token
            user.PasswordHash = (request.NewPassword); // Replace with your hashing logic
            user.PasswordResetToken = null;
            user.TokenExpiry = null;
            await _context.SaveChangesAsync();

            // Map User to UserDTO for response
            var userDto = new UserDTO
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                RoleName = user.Role?.RoleName,
                Status = user.Status
            };

            return Ok(new { message = "Password has been reset successfully.", user = userDto });
        }



    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
    public class ForgotPasswordRequest
    {
        public string Email { get; set; }
    }

    public class ResetPasswordRequest
    {
        public string Token { get; set; }
        public string NewPassword { get; set; }
    }

}
