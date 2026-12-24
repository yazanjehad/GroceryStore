using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GroceryStore.Core.Models;

[Table("CATEGORY")]
[Index("Name", Name = "SYS_C008348", IsUnique = true)]
public partial class Category
{
    [Key]
    [Column("CATEGORY_ID", TypeName = "NUMBER")]
    public decimal CategoryId { get; set; }

    [Column("NAME")]
    [StringLength(100)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column("DESCRIPTION")]
    [StringLength(400)]
    [Unicode(false)]
    public string? Description { get; set; }

    [InverseProperty("Category")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
