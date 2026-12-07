using Microsoft.EntityFrameworkCore;
using CampusTech.Models;
namespace CampusTech.Models;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
        
    }
   public DbSet<Device> Urunler { get; set; }
   public DbSet<Category> Kategoriler { get; set; }
   
}