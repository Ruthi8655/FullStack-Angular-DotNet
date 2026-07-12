using Microsoft.EntityFrameworkCore;
using projectt.Models;

namespace projectt.DAL
{
    public class SaleContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Donor> Donors { get; set; }
        public DbSet<Gift> Gifts { get; set; }

        public SaleContext(DbContextOptions<SaleContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().Property(u => u.Name).HasMaxLength(50);
            base.OnModelCreating(modelBuilder);
        }
    }
}
