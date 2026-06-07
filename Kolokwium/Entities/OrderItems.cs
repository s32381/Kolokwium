using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Kolokwium.Entities;

[PrimaryKey(nameof(OrderId), nameof(ProductId))]
public class Order_Items
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }
    
    [ForeignKey("OrderId")]
    public Orders Order { get; set; } = null;
    [ForeignKey("ProductId")]
    public Products Product { get; set; } = null;
}