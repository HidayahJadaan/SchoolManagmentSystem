using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("Register")]
        public IActionResult Register([FromBody] AuthDTOs.RegisterDTO dto)
        {
            if (dto.Role != "Admin" && dto.Role != "Student" && dto.Role != "Teacher")
            {
                return BadRequest("Role must be Admin, Student, or Teacher.");
            }

            User? existingUser = _context.Users.FirstOrDefault(u => u.Username == dto.Username);
            if (existingUser != null)
            {
                return BadRequest("Username already exists.");
            }

            User newUser = new User();
            newUser.Username = dto.Username;
            newUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            newUser.Role = dto.Role;

            _context.Users.Add(newUser);
            _context.SaveChanges();

            return Ok("User registered successfully.");
        }
        //===============================
        [HttpPost("Login")]
        public IActionResult Login([FromBody] AuthDTOs.LoginDTO dto)
        {
            User? user = _context.Users.FirstOrDefault(u => u.Username == dto.Username);
            if (user == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (isPasswordCorrect == false)
            {
                return Unauthorized("Invalid username or password.");
            }

            string token = CreateToken(user);

            string refreshToken = Guid.NewGuid().ToString();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.Now.AddDays(7);
            _context.SaveChanges();

            return Ok(new
            {
                Token = token,
                RefreshToken = refreshToken,
                Role = user.Role
            });
        }

        //===============================
        [HttpPost("RefreshToken")]
        public IActionResult RefreshToken([FromBody] AuthDTOs.RefreshTokenRequestDTO dto)
        {
            User? user = _context.Users.FirstOrDefault(u => u.RefreshToken == dto.RefreshToken);
            if (user == null || user.RefreshTokenExpiryTime < DateTime.Now)
            {
                return Unauthorized("Invalid or expired refresh token.");
            }

            string newToken = CreateToken(user);
            string newRefreshToken = Guid.NewGuid().ToString();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.Now.AddDays(7);
            _context.SaveChanges();

            return Ok(new
            {
                Token = newToken,
                RefreshToken = newRefreshToken
            });
        }

        //================================
        private string CreateToken(User user)
        {
            List<Claim> payload = new List<Claim>();
            payload.Add(new Claim(ClaimTypes.Name, user.Username));
            payload.Add(new Claim(ClaimTypes.Role, user.Role));

            string secretText = _config["Jwt:Key"]!;
            byte[] keyBytes = Encoding.UTF8.GetBytes(secretText);
            SymmetricSecurityKey secretKey = new SymmetricSecurityKey(keyBytes);
            SigningCredentials headerLock = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            JwtSecurityToken envelope = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: payload,
                expires: DateTime.Now.AddHours(3),
                signingCredentials: headerLock
            );

            string signedToken = new JwtSecurityTokenHandler().WriteToken(envelope);
            return signedToken;
        }
    }
}