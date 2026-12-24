using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GroceryStore.Core.Models;

[Table("UNIT")]
[Index("UnitName", Name = "SYS_C008344", IsUnique = true)]
public partial class Unit
{
    [Key]
    [Column("UNIT_ID", TypeName = "NUMBER")]
    public decimal UnitId { get; set; }

    [Column("UNIT_NAME")]
    [StringLength(50)]
    [Unicode(false)]
    public string UnitName { get; set; } = null!;

    [InverseProperty("Unit")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
