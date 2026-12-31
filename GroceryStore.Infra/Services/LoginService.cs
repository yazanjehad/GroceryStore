using System.Text;
using GroceryStore.Core.Constants;
using GroceryStore.Core.DTOs.Auth;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using GroceryStore.Core.Services;

namespace GroceryStore.Infra.Services;

public sealed class LoginService(
    ILoginRepository users,
    IRoleRepository roles,
    IJwtService jwt) : ILoginService
{
    public UserResponseDto Register(RegisterDto input)
    {
        if (string.IsNullOrWhiteSpace(input.Password) || input.Password.Length < 8 || Encoding.UTF8.GetByteCount(input.Password) > 72)
            throw new ArgumentException("Invalid password length.", nameof(input));

        var role = roles.GetAll().SingleOrDefault(role => role.RoleName == Roles.Customer)
            ?? throw new InvalidOperationException("The Customer role has not been configured.");

        var name = input.FullName.Trim();
        var email = input.Email.Trim().ToLowerInvariant();
        var phone = input.Phone?.Trim();
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(input.Password);
        var userId = users.Register((int)role.RoleId, name, email, passwordHash, phone);

        return new UserResponseDto(userId, name, email, string.IsNullOrEmpty(phone) ? null : phone, role.RoleName);
    }

    public LoginResponseDto Login(LoginDto input)
    {
        if (string.IsNullOrEmpty(input.Password) || Encoding.UTF8.GetByteCount(input.Password) > 72)
            throw new UnauthorizedAccessException();

        var user = users.GetByEmail(input.Email.Trim());
        if (user is null || user.IsActive != true || !BCrypt.Net.BCrypt.Verify(input.Password, user.PasswordHash))
            throw new UnauthorizedAccessException();

        var response = ToResponse(user);
        return new LoginResponseDto(jwt.GenerateToken(user, response.Role), response);
    }

    public UserResponseDto GetById(int userId)
    {
        var user = users.GetById(userId) ?? throw new KeyNotFoundException();
        if (user.IsActive != true)
            throw new UnauthorizedAccessException();

        return ToResponse(user);
    }

    private UserResponseDto ToResponse(Login user)
    {
        var role = user.Role ?? roles.GetById((int)user.RoleId)
            ?? throw new UnauthorizedAccessException();

        return new UserResponseDto((int)user.UserId, user.FullName, user.Email, user.Phone, role.RoleName);
    }
}
