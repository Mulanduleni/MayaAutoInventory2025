using MayaAutoInventory.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace MayaAutoInventory.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = default!;
        public DbSet<Warehouse> Warehouses { get; set; } = default!;
        public DbSet<Car> Cars { get; set; } = default!;
        public DbSet<CarMovementHistory> CarMovementHistory { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Map tables to SQL table names
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Warehouse>().ToTable("Warehouses");
            modelBuilder.Entity<Car>().ToTable("Cars");
            modelBuilder.Entity<CarMovementHistory>().ToTable("CarMovementHistory");

            // USER
            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasMaxLength(50);

            // WAREHOUSE
            modelBuilder.Entity<Warehouse>()
                .HasMany(w => w.Cars)
                .WithOne(c => c.Warehouse)
                .HasForeignKey(c => c.WarehouseID)
                .OnDelete(DeleteBehavior.Restrict);

            // CAR
            modelBuilder.Entity<Car>()
                .HasOne(c => c.AddedByUser)
                .WithMany()
                .HasForeignKey(c => c.AddedByUserID)
                .OnDelete(DeleteBehavior.Restrict);

            // MOVEMENT HISTORY
            modelBuilder.Entity<CarMovementHistory>()
                .HasKey(m => m.MovementID);

            modelBuilder.Entity<CarMovementHistory>()
                .HasOne(m => m.Car)
                .WithMany(c => c.MovementHistory)
                .HasForeignKey(m => m.CarID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CarMovementHistory>()
                .HasOne(m => m.FromWarehouse)
                .WithMany()
                .HasForeignKey(m => m.FromWarehouseID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CarMovementHistory>()
                .HasOne(m => m.ToWarehouse)
                .WithMany()
                .HasForeignKey(m => m.ToWarehouseID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CarMovementHistory>()
                .HasOne(m => m.MovedByUser)
                .WithMany()
                .HasForeignKey(m => m.MovedByUserID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
