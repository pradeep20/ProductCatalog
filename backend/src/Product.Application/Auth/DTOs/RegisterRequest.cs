using System.ComponentModel.DataAnnotations;

namespace Product.Application.Auth.DTOs;

public sealed record RegisterRequest(
    [param: Required, StringLength(64, MinimumLength = 3)] string Username,
    [param: Required, StringLength(128, MinimumLength = 8)] string Password);
