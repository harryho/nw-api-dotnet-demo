using Microsoft.EntityFrameworkCore;
using Northwind.Api.Entities;

namespace Northwind.Api.Data;

public class NorthwindContext : DbContext
{
    public NorthwindContext(DbContextOptions<NorthwindContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            // Map to the actual table name in the Northwind database (singular, not plural)
            entity.ToTable("Customer", "dbo");
            
            entity.HasKey(e => e.CustomerID);
            entity.Property(e => e.CustomerID).HasMaxLength(5).IsRequired();
            entity.Property(e => e.CompanyName).HasMaxLength(40).IsRequired();
            entity.Property(e => e.ContactName).HasMaxLength(30);
            entity.Property(e => e.ContactTitle).HasMaxLength(30);
            entity.Property(e => e.Address).HasMaxLength(60);
            entity.Property(e => e.City).HasMaxLength(15);
            entity.Property(e => e.Region).HasMaxLength(15);
            entity.Property(e => e.PostalCode).HasMaxLength(10);
            entity.Property(e => e.Country).HasMaxLength(15);
            entity.Property(e => e.Phone).HasMaxLength(24);
            entity.Property(e => e.Fax).HasMaxLength(24);
        });
    }
}