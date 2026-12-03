using System.ComponentModel.DataAnnotations;

namespace HackathonApi.Dtos;

public record RegisterRequest(
    [Required, StringLength(100, MinimumLength = 1)] string Name,
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(100, MinimumLength = 8)] string Password);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record LoginResponse(string Token, string Name, DateTime ExpiresAt);

public record UserResponse(int Id, string Name, string Email, DateTime CreatedAt);
