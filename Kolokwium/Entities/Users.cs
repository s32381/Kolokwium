using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Kolokwium.Entities;

[Table("Users")]
public class Users
{
    [Key]
    public int UserId { get; set; }
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;
    [MaxLength(100)]
    public string PasswordHash { get; set; } = string.Empty;
    [Column(TypeName = "date")]
    public DateTime CreatedAt { get; set; }

    public ICollection<Orders> Orders { get; set; } = [];
}