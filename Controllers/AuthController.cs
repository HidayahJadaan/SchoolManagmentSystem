using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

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
            if(dto.Role != "Admin" && dto.Role != "Student" && dto.Role != "Teacher")
            {
                return BadRequest("Invalid role. Role must be either 'Admin', 'Student', or 'Teacher'.");
            }

            if (_context.Users.Any(user => user.Username == dto.Username)) 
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

        //====================================
        [HttpPost("Login")]
        public IActionResult Login([FromBody] AuthDTOs.LoginDTO dto)
        {

            // Check if the user exists in the database
            var user = _context.Users.FirstOrDefault(u => u.Username == dto.Username);
          
            
            
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                return Unauthorized("Invalid username or password.");
            }


// JWT Token
            string token = CreateToken(user);

            // Refersh Token
            string refreshToken = Guid.NewGuid().ToString();
            user.RefreshToken = refreshToken;


            // Set the refresh token expiry time (e.g., 7 days)
            user.RefreshTokenExpiryTime = DateTime.Now.AddDays(7);
            _context.SaveChanges();

            return Ok(new { 
                Token = token,
                RefreshToken = refreshToken,

                role = user.Role
            });


        }

        //================================
        private string CreateToken(User user)
        {
            List<Claim> claims = new List<Claim>();

            claims.Add(new Claim(ClaimTypes.Name, user.Username));
            claims.Add(new Claim(ClaimTypes.Role, user.Role));

            byte[] keyBytes = Encoding.UTF8.GetBytes(_config["Jwt:Key"]!);

            SymmetricSecurityKey key = new SymmetricSecurityKey(keyBytes);

            SigningCredentials creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(3),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }










    }
}
