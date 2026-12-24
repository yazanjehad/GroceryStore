using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GroceryStore.Core.Models;

[Table("LOGIN")]
[Index("Email", Name = "SYS_C008339", IsUnique = true)]
public partial class Login
{
    [Key]
    [Column("USER_ID", TypeName = "NUMBER")]
    public decimal UserId { get; set; }

    [Column("ROLE_ID", TypeName = "NUMBER")]
    public decimal RoleId { get; set; }

    [Column("FULL_NAME")]
    [StringLength(120)]
    [Unicode(false)]
    public string FullName { get; set; } = null!;

    [Column("EMAIL")]
    [StringLength(150)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    [Column("PASSWORD_HASH")]
    [StringLength(255)]
    [Unicode(false)]
    public string PasswordHash { get; set; } = null!;

    [Column("PHONE")]
    [StringLength(30)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [Required]
    [Column("IS_ACTIVE", TypeName = "NUMBER(1)")]
    public bool? IsActive { get; set; }

    [Column("CREATED_AT")]
    [Precision(6)]
    public DateTime CreatedAt { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    [ForeignKey("RoleId")]
    [InverseProperty("Logins")]
    public virtual Role Role { get; set; } = null!;
}
