using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GroceryStore.Core.Models;

[Table("INVENTORYBATCH")]
[Index("ProductId", "ExpiryDate", Name = "IDX_BATCH_PRODUCT_EXP")]
public partial class Inventorybatch
{
    [Key]
    [Column("BATCH_ID", TypeName = "NUMBER")]
    public decimal BatchId { get; set; }

    [Column("PRODUCT_ID", TypeName = "NUMBER")]
    public decimal ProductId { get; set; }

    [Column("BATCH_CODE")]
    [StringLength(60)]
    [Unicode(false)]
    public string BatchCode { get; set; } = null!;

    [Column("QUANTITY", TypeName = "NUMBER(12,3)")]
    public decimal Quantity { get; set; }

    [Column("EXPIRY_DATE", TypeName = "DATE")]
    public DateTime? ExpiryDate { get; set; }

    [Column("RECEIVED_AT", TypeName = "DATE")]
    public DateTime ReceivedAt { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("Inventorybatches")]
    public virtual Product Product { get; set; } = null!;
}
