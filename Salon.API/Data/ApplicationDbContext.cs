using Microsoft.EntityFrameworkCore;
using Salon.Core.Entities;

namespace Salon.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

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

            // Конфигурация MasterService (many-to-many)
            modelBuilder.Entity<MasterService>()
                .HasKey(ms => new { ms.MasterId, ms.ServiceId });

            modelBuilder.Entity<MasterService>()
                .HasOne(ms => ms.Master)
                .WithMany(m => m.MasterServices)
                .HasForeignKey(ms => ms.MasterId);

            modelBuilder.Entity<MasterService>()
                .HasOne(ms => ms.Service)
                .WithMany(s => s.MasterServices)
                .HasForeignKey(ms => ms.ServiceId);
        }
    }
}