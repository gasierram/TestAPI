using Microsoft.EntityFrameworkCore;
using Test.Domain.Entities;

namespace Test.Infrastructure
{
    public class DataBaseContext : DbContext
    {
        public DataBaseContext(DbContextOptions<DataBaseContext> options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PhoneNumber).HasMaxLength(15);
                entity.Property(e => e.Address).HasMaxLength(200);
                entity.Property(e => e.IdentificationNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
                entity.Property(e => e._isActive).HasColumnName("IsActive");
            });
            modelBuilder.Entity<User>().OwnsOne(e => e.FullName, conf =>
            {
                conf.Property(x => x.Value).HasColumnName("Name");
            });

            modelBuilder.Entity<User>().OwnsOne(e => e.DocumentType, conf =>
            {
                conf.Property(x => x.Value).HasColumnName("DocumentType");
            });

            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount);
                entity.Property(e => e.Discount);
                entity.Property(e => e.Tax);
                entity.Property(e => e.BilledTo).HasColumnName("CustomerId");
            });

            base.OnModelCreating(modelBuilder);
        }

    }
}
