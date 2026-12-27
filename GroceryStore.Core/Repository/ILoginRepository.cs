using System.Collections.Generic;
using GroceryStore.Core.Models;

namespace GroceryStore.Core.Repository;

public interface ILoginRepository
{
    List<Login> GetAll();
    Login? GetById(int userId);
    Login? GetByEmail(string email);
    int Register(int roleId, string fullName, string email, string passwordHash, string? phone = null);
    int SetActive(int userId, bool isActive);
    int UpdatePassword(int userId, string passwordHash);
}