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
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
    }
}
