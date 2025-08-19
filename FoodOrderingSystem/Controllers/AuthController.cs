// Controllers/AuthController.cs
using FoodOrderingSystem.Models;
using FoodOrderingSystem.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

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

    // POST: api/Auth/login
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDto login)
    {
        // 1️⃣ Validate credentials
        var user = _context.Users.FirstOrDefault(u => u.Username == login.Username && u.Password == login.Password);
        if (user == null)
            return Unauthorized(new { message = "Invalid credentials" });

        // 2️⃣ Generate JWT token
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"] ?? "ThisIsASecretKeyForJWT");

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role) // Role claim
            }),
            Expires = DateTime.UtcNow.AddMinutes(double.Parse(_config["Jwt:DurationInMinutes"] ?? "60")),
            Issuer = _config["Jwt:Issuer"] ?? "FoodApi",
            Audience = _config["Jwt:Audience"] ?? "FoodApiUsers",
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);

        // 3️⃣ Return token
        return Ok(new
        {
            Username = user.Username,
            Role = user.Role,
            Token = tokenString
        });
    }
}
