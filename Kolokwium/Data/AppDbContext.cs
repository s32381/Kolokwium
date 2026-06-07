using Kolokwium.Entities;
using Microsoft.EntityFrameworkCore;
 
namespace Kolokwium.Data;

public class AppDbContext : DbContext
{
    protected AppDbContext()
    {
        
    }
    public AppDbContext(DbContextOptions options) : base(options)
    {
        
    }
    
    public DbSet<Users> Users { get; set; }
    public DbSet<Orders> Orders { get; set; }
    public DbSet<Products> Products { get; set; }
    public DbSet<Payments> Payments { get; set; }
    public DbSet<Order_Items> Order_Items { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Users>().HasData(new List<Users>()
        {
            
        });
        modelBuilder.Entity<Orders>().HasData(new List<Orders>()
        {
            
        });
        modelBuilder.Entity<Products>().HasData(new List<Products>()
        {
            
        });
        modelBuilder.Entity<Payments>().HasData(new List<Payments>()
        {
            
        });
        modelBuilder.Entity<Order_Items>().HasData(new List<Order_Items>()
        {
            
        });
        
        base.OnModelCreating(modelBuilder);
    }
    
    
}