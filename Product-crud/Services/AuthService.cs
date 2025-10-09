using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Product_crud.Data;
using Product_crud.DTO;
using Product_crud.Interface;
using Product_crud.Models;

namespace Product_crud.Services;

public class AuthService : IAuthservise
{
    private readonly ApplicationDbContext _context;
    private readonly JwtSettings _jwtSettings;

    public AuthService(ApplicationDbContext context, IOptions<JwtSettings> jwtSettings)
    {
        _context = context;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<AuthResponseDTO?> LoginAsync(LoginDTO loginDTO)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => (u.Username == loginDTO.UsernameOrEmail
        || u.Email == loginDTO.UsernameOrEmail) && u.IsActive);

        if (user == null)
        {
            return null;
        }

        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDTO.Password, user.PasswordHash);
        if (!isPasswordValid)
        {
            return null;
        }

        var token = GenerateJwtToken(user);
        var ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);
        
        return new AuthResponseDTO
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            Token = token,
            ExpiresAt = ExpiresAt
        };
    }

    public async Task<AuthResponseDTO?> RegisterAsync(RegisterDTO registerDTO)
    {
        if (await UserExistsAsync(registerDTO.Username, registerDTO.Email))
        {
            return null;
        }

        var PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDTO.Password);
        var user = new Users
        {
            Username = registerDTO.Username,
            Email = registerDTO.Email,
            PasswordHash = PasswordHash,
            Role = "User",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsActive = true,
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var token = GenerateJwtToken(user);
        var ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);

        return new AuthResponseDTO
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            Token = token,
            ExpiresAt = ExpiresAt
        };
    }

    public async Task<bool> UserExistsAsync(string username, string email)
    {
        var user = await _context.Users.AnyAsync(u => u.Username == username || u.Email == email);
        return user;
    }

    private string GenerateJwtToken(Users user)
    {
        var securityKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);

    }
}
