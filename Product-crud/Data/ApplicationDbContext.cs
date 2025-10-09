using System;
using Microsoft.EntityFrameworkCore;
using Product_crud.Models;

namespace Product_crud.Data;

public class ApplicationDbContext : DbContext
{

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {

    }

    public DbSet<ProductModel> Products { get; set; }
    public DbSet<Users> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ProductModel>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Stock).IsRequired();
            entity.Property(e => e.createdAt).HasDefaultValueSql("GETDATE()");
        });

        modelBuilder.Entity<Users>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.Role).IsRequired().HasDefaultValue("User");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETDATE()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<ProductModel>().HasData(
            new ProductModel
            {
                Id = 1,
                Name = "Sample Product 1",
                Description = "This is a sample product",
                Price = 9.99M,
                Stock = 100,
                createdAt = DateTime.Now
            },
            new ProductModel
            {
                Id = 2,
                Name = "Sample Product 2",
                Description = "This is another sample product",
                Price = 19.99M,
                Stock = 50,
                createdAt = DateTime.Now
            }
        );
    }

}
