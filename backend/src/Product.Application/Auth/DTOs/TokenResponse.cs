namespace Product.Application.Auth.DTOs;

public sealed record TokenResponse(string AccessToken, DateTime ExpiresAtUtc);
