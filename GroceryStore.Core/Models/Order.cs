using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GroceryStore.Core.Models;

[Table("ORDERS")]
[Index("UserId", "Status", Name = "IDX_ORDERS_USER_STATUS")]
public partial class Order
{
    [Key]
    [Column("ORDER_ID", TypeName = "NUMBER")]
    public decimal OrderId { get; set; }

    [Column("USER_ID", TypeName = "NUMBER")]
    public decimal? UserId { get; set; }

    [Column("CUSTOMER_NAME")]
    [StringLength(120)]
    [Unicode(false)]
    public string CustomerName { get; set; } = null!;

    [Column("CUSTOMER_PHONE")]
    [StringLength(30)]
    [Unicode(false)]
    public string CustomerPhone { get; set; } = null!;

    [Column("DELIVERY_ADDRESS")]
    [StringLength(400)]
    [Unicode(false)]
    public string DeliveryAddress { get; set; } = null!;

    [Column("PAYMENT_METHOD")]
    [StringLength(30)]
    [Unicode(false)]
    public string PaymentMethod { get; set; } = null!;

    [Column("STATUS")]
    [StringLength(30)]
    [Unicode(false)]
    public string Status { get; set; } = null!;

    [Column("TOTAL_AMOUNT", TypeName = "NUMBER(12,2)")]
    public decimal TotalAmount { get; set; }

    [Column("CREATED_AT")]
    [Precision(6)]
    public DateTime CreatedAt { get; set; }

    [InverseProperty("Order")]
    public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();

    [ForeignKey("UserId")]
    [InverseProperty("Orders")]
    public virtual Login? User { get; set; }
}
