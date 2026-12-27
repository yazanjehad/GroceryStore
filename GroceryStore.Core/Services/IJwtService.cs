using GroceryStore.Core.Models;

namespace GroceryStore.Core.Services;

public interface IJwtService
{
    string GenerateToken(Login user, string roleName);
}