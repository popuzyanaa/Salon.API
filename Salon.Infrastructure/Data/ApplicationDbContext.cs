using Microsoft.EntityFrameworkCore;
using Salon.Core.Entities;
using Salon.Core;

namespace Salon.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Master> Masters { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<WorkingHours> WorkingHours { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<SalonSettings> SalonSettings { get; set; }
        public DbSet<MasterService> MasterServices { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Master)
                .WithMany(m => m.Bookings)
                .HasForeignKey(b => b.MasterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Service)
                .WithMany(s => s.Bookings)
                .HasForeignKey(b => b.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MasterService>()
                .HasKey(ms => new { ms.MasterId, ms.ServiceId });

            modelBuilder.Entity<WorkingHours>()
                .HasOne(w => w.Master)
                .WithMany(m => m.WorkingHours)
                .HasForeignKey(w => w.MasterId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}