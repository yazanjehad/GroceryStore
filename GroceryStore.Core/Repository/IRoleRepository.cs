using System.Collections.Generic;
using GroceryStore.Core.Models;

namespace GroceryStore.Core.Repository;

public interface IRoleRepository
{
    List<Role> GetAll();
    Role? GetById(int roleId);
    int Create(string roleName);
    int Update(int roleId, string roleName);
    int Delete(int roleId);
}