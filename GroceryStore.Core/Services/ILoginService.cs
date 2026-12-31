using GroceryStore.Core.DTOs.Auth;

namespace GroceryStore.Core.Services;

public interface ILoginService
{
    UserResponseDto Register(RegisterDto input);
    LoginResponseDto Login(LoginDto input);
    UserResponseDto GetById(int userId);
}
