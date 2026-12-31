namespace GroceryStore.Core.DTOs.Auth;

public sealed class RegisterDto
{
    public string FullName { get; init; } = "";
    public string Email { get; init; } = "";
    public string Password { get; init; } = "";
    public string? Phone { get; init; }
}

public sealed class LoginDto
{
    public string Email { get; init; } = "";
    public string Password { get; init; } = "";
}

public sealed record UserResponseDto(int UserId, string FullName, string Email, string? Phone, string Role);
public sealed record LoginResponseDto(string AccessToken, UserResponseDto User);
