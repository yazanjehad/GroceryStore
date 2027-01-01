using System.Text;
using GroceryStore.Core.Constants;
using GroceryStore.Core.DTOs.Auth;
using GroceryStore.Core.Exceptions;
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
        var role = roles.GetAll()
            .SingleOrDefault(r => string.Equals(r.RoleName, Roles.Customer, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException("errors.ERR_INVALID_ROLE");

        var name = input.FullName.Trim();
        var email = input.Email.Trim().ToLowerInvariant();
        var phone = string.IsNullOrWhiteSpace(input.Phone) ? null : input.Phone.Trim();
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(input.Password);
        var userId = users.Register((int)role.RoleId, name, email, passwordHash, phone);

        return new UserResponseDto(userId, name, email, phone, role.RoleName);
    }

    public LoginResponseDto Login(LoginDto input)
    {
        if (string.IsNullOrEmpty(input.Password) || Encoding.UTF8.GetByteCount(input.Password) > 72)
            throw new InvalidCredentialsException();

        var email = input.Email.Trim().ToLowerInvariant();
        var user = users.GetByEmail(email);

        if (user is null || string.IsNullOrWhiteSpace(user.PasswordHash) || !BCrypt.Net.BCrypt.Verify(input.Password, user.PasswordHash))
            throw new InvalidCredentialsException();

        if (user.IsActive != true)
            throw new AccountInactiveException();

        var response = ToResponse(user);
        return new LoginResponseDto(jwt.GenerateToken(user, response.Role), response);
    }

    public UserResponseDto GetById(int userId)
    {
        var user = users.GetById(userId) ?? throw new KeyNotFoundException();
        if (user.IsActive != true)
            throw new AccountInactiveException();

        return ToResponse(user);
    }

    private UserResponseDto ToResponse(Login user)
    {
        var role = user.Role ?? roles.GetById((int)user.RoleId)
            ?? throw new InvalidCredentialsException();

        return new UserResponseDto((int)user.UserId, user.FullName, user.Email, user.Phone, role.RoleName);
    }
}