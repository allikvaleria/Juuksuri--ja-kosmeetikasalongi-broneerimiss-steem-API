using Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Broneeringud> Broneeringuds { get; set; }
        public DbSet<Meeldetuletused> Meeldetuletuseds { get; set; }
        public DbSet<TootajaService> TootajaServices { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<TootajaService>()
                .HasKey(ts => new { ts.TootajaId, ts.ServiceId });
            modelBuilder.Entity<TootajaService>()
                .HasOne(ts => ts.Tootaja)
                .WithMany(u => u.TootajaServices)
                .HasForeignKey(ts => ts.TootajaId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<TootajaService>()
                .HasOne(ts => ts.Service)
                .WithMany(s => s.TootajaServices)
                .HasForeignKey(ts => ts.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
