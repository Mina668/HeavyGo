using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HeavyGo_Project.Models
{
    public class HeavyGoContext : IdentityDbContext<AspNetUser>
    {
        public HeavyGoContext(DbContextOptions<HeavyGoContext> options) : base(options) { }

        public DbSet<Order> Orders { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<DriverOrderRequest> DriverOrderRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // sets up all Identity tables

            // Configure your app-specific tables
            modelBuilder.Entity<Order>()
                .HasKey(o => o.OrderId);

            modelBuilder.Entity<Review>()
                .HasKey(r => r.ReviewId);

            modelBuilder.Entity<DriverOrderRequest>()
                .HasKey(d => d.Id);
        }
    }
}
