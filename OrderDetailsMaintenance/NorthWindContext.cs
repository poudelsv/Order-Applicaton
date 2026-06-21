using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace OrderDetailsMaintenance
{
    public partial class NorthwindContext : DbContext
    {
        public NorthwindContext()
        {
        }

        public NorthwindContext(DbContextOptions<NorthwindContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Customer> Customers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    ConfigurationManager.ConnectionStrings["Northwind"].ConnectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => e.CustomerId);

                entity.Property(e => e.CustomerId)
                    .HasMaxLength(5)
                    .IsFixedLength()
                    .HasColumnName("CustomerID");

                entity.Property(e => e.ContactName)
                    .HasMaxLength(30);

                entity.Property(e => e.Address)
                    .HasMaxLength(60);

                entity.Property(e => e.City)
                    .HasMaxLength(15);

                entity.Property(e => e.Country)
                    .HasMaxLength(15);
            });
        }
    }
}