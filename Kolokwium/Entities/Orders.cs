using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace Kolokwium.Entities;

[Table("Orders")]
public class Orders
{
    [Key]
    public int OrderId { get; set; }
    [Column(TypeName = "date")]
    public DateTime OrderDate { get; set; }
    [MaxLength(100)]
    public string Status { get; set; } = string.Empty;
    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalAmount { get; set; }

    [ForeignKey("UserId")] 
    public Users User { get; set; } = null;
    
}