
using Microsoft.EntityFrameworkCore;
using WWImpCustomers.Infrastructure.Entities;

namespace WWImpCustomers.Infrastructure
{
    public class WwiDbContext : DbContext
    {
        public WwiDbContext(DbContextOptions<WwiDbContext> options) : base(options) { }

        public DbSet<Customer> Customers => Set<Customer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customers", schema: "Sales");

                entity.HasKey(e => e.CustomerId);
                entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
                entity.Property(e => e.CustomerName).HasColumnName("CustomerName").HasMaxLength(100);
                entity.Property(e => e.PhoneNumber).HasColumnName("PhoneNumber").HasMaxLength(20);
                entity.Property(e => e.FaxNumber).HasColumnName("FaxNumber").HasMaxLength(20);
                entity.Property(e => e.WebsiteUrl).HasColumnName("WebsiteURL").HasMaxLength(256);
                entity.Property(e => e.DeliveryAddressLine1).HasColumnName("DeliveryAddressLine1").HasMaxLength(60);
                entity.Property(e => e.DeliveryAddressLine2).HasColumnName("DeliveryAddressLine2").HasMaxLength(60);
                entity.Property(e => e.DeliveryPostalCode).HasColumnName("DeliveryPostalCode").HasMaxLength(10);

                // Additional columns in WWI are available if needed (CategoryID, IsOnCreditHold, etc.)
            });
        }
    }
}
