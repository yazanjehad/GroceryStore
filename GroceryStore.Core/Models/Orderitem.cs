using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GroceryStore.Core.Models;

[Table("ORDERITEM")]
[Index("OrderId", Name = "IDX_ORDERITEM_ORDER")]
public partial class Orderitem
{
    [Key]
    [Column("ORDER_ITEM_ID", TypeName = "NUMBER")]
    public decimal OrderItemId { get; set; }

    [Column("ORDER_ID", TypeName = "NUMBER")]
    public decimal OrderId { get; set; }

    [Column("PRODUCT_ID", TypeName = "NUMBER")]
    public decimal ProductId { get; set; }

    [Column("QUANTITY", TypeName = "NUMBER(12,3)")]
    public decimal Quantity { get; set; }

    [Column("UNIT_PRICE", TypeName = "NUMBER(12,2)")]
    public decimal UnitPrice { get; set; }

    [ForeignKey("OrderId")]
    [InverseProperty("Orderitems")]
    public virtual Order Order { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("Orderitems")]
    public virtual Product Product { get; set; } = null!;
    public string ProductName { get; set; }
}
