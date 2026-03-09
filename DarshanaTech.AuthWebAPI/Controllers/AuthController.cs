using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DarshanaTech.AuthWebAPI.Data;
using DarshanaTech.AuthWebAPI.Entities;

namespace DarshanaTech.AuthWebAPI.Controllers;

/// <summary>
/// Generic authentication API for SaaS applications. Provides JWT token generation.
/// Superadmins are stored in DB; only bootstrap key holder can create new ones.
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly AuthDbContext _db;

    public AuthController(IConfiguration configuration, AuthDbContext db)
    {
        _configuration = configuration;
        _db = db;
    }

    /// <summary>Login to obtain JWT token. Validates credentials against database.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return Unauthorized(new { error = "Invalid credentials" });

        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == request.Email, ct);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized(new { error = "Invalid credentials" });

        var token = GenerateToken(user.Email, user.Role);
        var expiresIn = int.Parse(_configuration["Jwt:ExpiresInSeconds"] ?? "3600");
        return Ok(new { token, expiresIn });
    }

    /// <summary>
    /// Create a new SuperAdmin. Requires X-Bootstrap-Key header matching SuperAdmin:BootstrapKey in config.
    /// Only you (holder of the secret key) should create superadmins. Never expose the key.
    /// </summary>
    [HttpPost("bootstrap-superadmin")]
    [AllowAnonymous]
    public async Task<IActionResult> BootstrapSuperAdmin(
        [FromHeader(Name = "X-Bootstrap-Key")] string? bootstrapKey,
        [FromBody] BootstrapSuperAdminRequest request,
        CancellationToken ct)
    {
        var expectedKey = _configuration["SuperAdmin:BootstrapKey"]
            ?? Environment.GetEnvironmentVariable("SUPERADMIN_BOOTSTRAP_KEY");

        if (string.IsNullOrEmpty(expectedKey))
            return StatusCode(500, new { error = "Bootstrap key not configured. Set SuperAdmin:BootstrapKey or SUPERADMIN_BOOTSTRAP_KEY." });

        if (string.IsNullOrEmpty(bootstrapKey) || !bootstrapKey.Equals(expectedKey, StringComparison.Ordinal))
            return Unauthorized(new { error = "Invalid or missing bootstrap key" });

        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { error = "Email and password are required" });

        if (request.Password.Length < 8)
            return BadRequest(new { error = "Password must be at least 8 characters" });

        var exists = await _db.Users.AnyAsync(u => u.Email == request.Email, ct);
        if (exists)
            return Conflict(new { error = "A user with this email already exists" });

        var user = new User
        {
            Email = request.Email.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, BCrypt.Net.BCrypt.GenerateSalt(12)),
            Role = "SuperAdmin"
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(Login), new { email = user.Email }, new { message = "SuperAdmin created successfully" });
    }

    private string GenerateToken(string email, string role)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            _configuration["Jwt:Key"] ?? "YourSuperSecretKeyThatIsAtLeast32CharactersLong!"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Name, email),
            new Claim(ClaimTypes.Role, role)
        };

        var expiresIn = int.Parse(_configuration["Jwt:ExpiresInSeconds"] ?? "3600");
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddSeconds(expiresIn),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public record LoginRequest(string? Email, string? Password);

public record BootstrapSuperAdminRequest(string? Email, string? Password);
