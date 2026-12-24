using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GroceryStore.Core.Models;

[Table("ROLE")]
[Index("RoleName", Name = "SYS_C008329", IsUnique = true)]
public partial class Role
{
    [Key]
    [Column("ROLE_ID", TypeName = "NUMBER")]
    public decimal RoleId { get; set; }

    [Column("ROLE_NAME")]
    [StringLength(50)]
    [Unicode(false)]
    public string RoleName { get; set; } = null!;

    [InverseProperty("Role")]
    public virtual ICollection<Login> Logins { get; set; } = new List<Login>();
}
