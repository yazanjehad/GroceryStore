using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace GroceryStore.Core.Common
{
    public interface IDbContext
    {

        public DbConnection GetConnection { get; }
    }
}
