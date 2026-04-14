using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using WarehouseTracker.Entities.Models;

namespace WarehouseTracker.Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Box> Boxes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Product - Box ilişkisi
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Box)
                .WithMany(b => b.Products)
                .HasForeignKey(p => p.BoxId)
                .OnDelete(DeleteBehavior.SetNull);

            // ProductCode unique olsun
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.ProductCode)
                .IsUnique();

            // BoxCode unique olsun
            modelBuilder.Entity<Box>()
                .HasIndex(b => b.BoxCode)
                .IsUnique();
        }
    }
}
