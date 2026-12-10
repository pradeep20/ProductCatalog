using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Product.Application.Auth.DTOs;
using Product.Domain.Entities;
using Product.Infrastructure.Data;

namespace Product.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    AppDbContext dbContext,
    IConfiguration configuration,
    IPasswordHasher<UserAccount> passwordHasher) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<TokenResponse>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var username = request.Username.Trim();
        var normalizedUsername = username.ToUpperInvariant();
        if (await dbContext.UserAccounts.AnyAsync(
                user => user.NormalizedUsername == normalizedUsername,
                cancellationToken))
        {
            return Conflict(new { error = "Username is already registered." });
        }

        var account = new UserAccount
        {
            Username = username,
            NormalizedUsername = normalizedUsername,
            CreatedAtUtc = DateTime.UtcNow
        };
        account.PasswordHash = passwordHasher.HashPassword(account, request.Password);
        dbContext.UserAccounts.Add(account);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(CreateToken(account));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var normalizedUsername = request.Username.Trim().ToUpperInvariant();
        var account = await dbContext.UserAccounts.SingleOrDefaultAsync(
            user => user.NormalizedUsername == normalizedUsername,
            cancellationToken);

        if (account is null || passwordHasher.VerifyHashedPassword(
                account, account.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { error = "Invalid username or password." });
        }

        return Ok(CreateToken(account));
    }

    private TokenResponse CreateToken(UserAccount account)
    {
        var signingKey = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT signing key is not configured.");
        var issuer = configuration["Jwt:Issuer"] ?? "Product.Api";
        var audience = configuration["Jwt:Audience"] ?? "Product.Client";
        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(60);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, account.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, account.Username),
            new Claim(ClaimTypes.Role, account.Role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(issuer, audience, claims, now, expiresAt, credentials);

        return new TokenResponse(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
