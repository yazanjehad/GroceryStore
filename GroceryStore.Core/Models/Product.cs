using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GroceryStore.Core.Models;

[Table("PRODUCT")]
[Index("CategoryId", Name = "IDX_PRODUCT_CATEGORY")]
public partial class Product
{
    [Key]
    [Column("PRODUCT_ID", TypeName = "NUMBER")]
    public decimal ProductId { get; set; }

    [Column("CATEGORY_ID", TypeName = "NUMBER")]
    public decimal CategoryId { get; set; }

    [Column("UNIT_ID", TypeName = "NUMBER")]
    public decimal UnitId { get; set; }

    [Column("NAME")]
    [StringLength(150)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column("DESCRIPTION")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Description { get; set; }

    [Column("PRICE", TypeName = "NUMBER(12,2)")]
    public decimal Price { get; set; }

    [Column("IMAGE_URL")]
    [StringLength(500)]
    [Unicode(false)]
    public string? ImageUrl { get; set; }

    [Required]
    [Column("IS_ACTIVE", TypeName = "NUMBER(1)")]
    public bool? IsActive { get; set; }

    [Column("CREATED_AT")]
    [Precision(6)]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("Products")]
    public virtual Category Category { get; set; } = null!;

    [InverseProperty("Product")]
    public virtual ICollection<Inventorybatch> Inventorybatches { get; set; } = new List<Inventorybatch>();

    [InverseProperty("Product")]
    public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();

    [ForeignKey("UnitId")]
    [InverseProperty("Products")]
    public virtual Unit Unit { get; set; } = null!;
}
