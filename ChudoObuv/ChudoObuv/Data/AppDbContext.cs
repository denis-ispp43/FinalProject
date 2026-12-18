using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChudoObuv.Data
{
    public class DbRole
    {
        [Key]
        public int RoleId { get; set; }
        [Required, MaxLength(100)]
        public string RoleName { get; set; } = string.Empty;
        public List<DbUser> Users { get; set; } = new();
    }

    public class DbUser
    {
        [Key]
        public int UserId { get; set; }
        [Required, MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;
        [MaxLength(100)]
        public string? MiddleName { get; set; }
        [Required, MaxLength(100)]
        public string Login { get; set; } = string.Empty;

        public int RoleId { get; set; }
        [ForeignKey(nameof(RoleId))]
        public DbRole Role { get; set; } = null!;

        public List<DbOrder> Orders { get; set; } = new();
    }

    public class DbCategory
    {
        [Key]
        public int CategoryId { get; set; }
        [Required, MaxLength(100)]
        public string CategoryName { get; set; } = string.Empty;
        public List<DbShoe> Shoes { get; set; } = new();
    }

    public class DbSubcategory
    {
        [Key]
        public int SubcategoryId { get; set; }
        [Required, MaxLength(100)]
        public string SubcategoryName { get; set; } = string.Empty;
        public List<DbShoe> Shoes { get; set; } = new();
    }

    public class DbManufacturer
    {
        [Key]
        public int ManufacturerId { get; set; }
        [Required, MaxLength(150)]
        public string ManufacturerName { get; set; } = string.Empty;
        public List<DbShoe> Shoes { get; set; } = new();
    }

    public class DbShoe
    {
        [Key]
        public int ShoeId { get; set; }
        [Required, MaxLength(250)]
        public string ShoeName { get; set; } = string.Empty;

        public int CategoryId { get; set; }
        [ForeignKey(nameof(CategoryId))]
        public DbCategory Category { get; set; } = null!;

        public int SubcategoryId { get; set; }
        [ForeignKey(nameof(SubcategoryId))]
        public DbSubcategory Subcategory { get; set; } = null!;

        public int ManufacturerId { get; set; }
        [ForeignKey(nameof(ManufacturerId))]
        public DbManufacturer Manufacturer { get; set; } = null!;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required, MaxLength(500)]
        public string Composition { get; set; } = string.Empty;

        [Required, MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? ImagePath { get; set; }

        public List<DbProductItem> ProductItems { get; set; } = new();
    }

    public class DbSize
    {
        [Key]
        public int SizeId { get; set; }
        [Column(TypeName = "decimal(4,1)")]
        public decimal SizeValue { get; set; }
        public List<DbProductItem> ProductItems { get; set; } = new();
    }

    public class DbProductItem
    {
        [Key]
        public int ProductItemId { get; set; }

        public int ShoeId { get; set; }
        [ForeignKey(nameof(ShoeId))]
        public DbShoe Shoe { get; set; } = null!;

        public int SizeId { get; set; }
        [ForeignKey(nameof(SizeId))]
        public DbSize Size { get; set; } = null!;

        public int AvailableQuantity { get; set; }
        public List<DbOrderItem> OrderItems { get; set; } = new();
    }

    public class DbOrder
    {
        [Key]
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }

        public int UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public DbUser User { get; set; } = null!;

        public List<DbOrderItem> OrderItems { get; set; } = new();
    }

    public class DbOrderItem
    {
        [Key]
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }
        [ForeignKey(nameof(OrderId))]
        public DbOrder Order { get; set; } = null!;

        public int ProductItemId { get; set; }
        [ForeignKey(nameof(ProductItemId))]
        public DbProductItem ProductItem { get; set; } = null!;

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }
    }

    public class AppDbContext : DbContext
    {
        public DbSet<DbRole> Roles { get; set; }
        public DbSet<DbUser> Users { get; set; }
        public DbSet<DbCategory> Categories { get; set; }
        public DbSet<DbSubcategory> Subcategories { get; set; }
        public DbSet<DbManufacturer> Manufacturers { get; set; }
        public DbSet<DbShoe> Shoes { get; set; }
        public DbSet<DbSize> Sizes { get; set; }
        public DbSet<DbProductItem> ProductItems { get; set; }
        public DbSet<DbOrder> Orders { get; set; }
        public DbSet<DbOrderItem> OrderItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=ChudoObuvDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DbRole>().ToTable("Roles");
            modelBuilder.Entity<DbUser>().ToTable("Users");
            modelBuilder.Entity<DbCategory>().ToTable("Categories");
            modelBuilder.Entity<DbSubcategory>().ToTable("Subcategories");
            modelBuilder.Entity<DbManufacturer>().ToTable("Manufacturers");
            modelBuilder.Entity<DbShoe>().ToTable("Shoes");
            modelBuilder.Entity<DbSize>().ToTable("Sizes");
            modelBuilder.Entity<DbProductItem>().ToTable("ProductItems");
            modelBuilder.Entity<DbOrder>().ToTable("Orders");
            modelBuilder.Entity<DbOrderItem>().ToTable("OrderItems");

            modelBuilder.Entity<DbRole>().HasIndex(r => r.RoleName).IsUnique();
            modelBuilder.Entity<DbUser>().HasIndex(u => u.Login).IsUnique();
            modelBuilder.Entity<DbCategory>().HasIndex(c => c.CategoryName).IsUnique();
            modelBuilder.Entity<DbSubcategory>().HasIndex(s => s.SubcategoryName).IsUnique();
            modelBuilder.Entity<DbManufacturer>().HasIndex(m => m.ManufacturerName).IsUnique();
            modelBuilder.Entity<DbSize>().HasIndex(s => s.SizeValue).IsUnique();
            modelBuilder.Entity<DbProductItem>().HasIndex(p => new { p.ShoeId, p.SizeId }).IsUnique();
        }
    }
}
