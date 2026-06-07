using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Kolokwium.Entities;

[Table("Payments")]
public class Payments
{
    [Key]
    public int PaymentId { get; set; }
    [MaxLength(100)]
    public string PaymentMethod { get; set; } = string.Empty;
    [Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }
    [MaxLength(100)]
    public string PaymentStatus { get; set; } = string.Empty;

    [ForeignKey("OrderId")] 
    public Orders Order { get; set; } = null;
}