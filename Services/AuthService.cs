using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using UserJournal.Data;
using UserJournal.DTO;
using UserJournal.Models;

namespace UserJournal.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    /// <summary>
    /// Retrieves or creates the user identified by <paramref name="code"/>
    /// and returns a signed JWT.
    /// </summary>
    public async Task<TokenInfo> RememberMeAsync(string code)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Code == code);

        if (user is null)
        {
            user = new AppUser { Code = code };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

        string token = GenerateToken(user);
        return new TokenInfo(token);
    }

    private string GenerateToken(AppUser user)
    {
        string secret = _config["Jwt:Secret"]
            ?? throw new InvalidOperationException("Jwt:Secret is not configured.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim("code", user.Code)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "UserJournal",
            audience: _config["Jwt:Audience"] ?? "UserJournalUsers",
            claims: claims,
            expires: DateTime.UtcNow.AddDays(30),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
