using Microsoft.EntityFrameworkCore;
using RezervationMPA101.Models;

namespace RezervationMPA101.Contexts
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<City> Cities { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<Rezervation> Rezes { get; set; }
    }
}
