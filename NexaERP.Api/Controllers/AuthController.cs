using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NexaERP.Domain.Entities;
using NexaERP.Infrastructure.Data;

namespace NexaERP.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;
    public AuthController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public record RegisterUser(string Username, string Password);
    public record LoginUser(string Username, string Password);

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUser request)
    {
        // For security(BCrypt or Identity) must be used but for now we will use dummy hash
        var dummyHash = request.Password + "_hashed";
        
        var user = new User(request.Username, dummyHash, "Admin");
        await _dbContext.Users.AddAsync(user);
        await _dbContext.SaveChangesAsync();
        
        return Ok(new { Message = "Successfully registered user" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUser request)
    {
        var dummyHash = request.Password + "_hashed";
        
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
        if (user == null || !user.IsActive) 
            return Unauthorized(new { message = "Invalid credentials or inactive user" });
        
        var token = GenerateJwtToken(user);
        return Ok(new { Message = "Successfully logged in", token });
    }



    private string GenerateJwtToken(User user)
    {
        // সিকিউরিটি কি: এটি appsettings.json থেকে আসা উচিত এবং অন্তত ৩২ ক্যারেক্টার হতে হবে
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("MySuperSecretKeyForNexaErpSystem2024!!"));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        
        // Claims: টোকেনের ভেতরে ইউজারের ইনফরমেশন রাখা হয়
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: "NexaERP",
            audience: "NexaERPUsers",
            claims: claims,
            expires: DateTime.Now.AddHours(2),
            signingCredentials: credentials
        );
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}