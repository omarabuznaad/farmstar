using FarmStar.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FarmStar.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Goverate> Goverates { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Time> Times { get; set; }
        public DbSet<TimesItems> TimesItems { get; set; }
        public DbSet<User> Users { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}
