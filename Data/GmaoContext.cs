using Microsoft.EntityFrameworkCore;
using ProjectGmao.Models;
using System;

namespace ProjectGmao.Data
{
    /// <summary>
    /// Entity Framework DbContext for GMAO system
    /// </summary>
    public class GmaoContext : DbContext
    {
        public GmaoContext(DbContextOptions<GmaoContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<MaintenanceRequest> MaintenanceRequests { get; set; }
        public DbSet<MaintenanceTask> MaintenanceTasks { get; set; }
        public DbSet<MaintenanceSchedule> MaintenanceSchedules { get; set; }
        public DbSet<Part> Parts { get; set; }
        public DbSet<PartInventory> PartInventories { get; set; }
        public DbSet<AssetHistory> AssetHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure decimal precision
            modelBuilder.Entity<Asset>().Property(a => a.AcquisitionCost).HasPrecision(18, 2);
            modelBuilder.Entity<MaintenanceRequest>().Property(mr => mr.EstimatedCost).HasPrecision(18, 2);
            modelBuilder.Entity<MaintenanceRequest>().Property(mr => mr.ActualCost).HasPrecision(18, 2);
            modelBuilder.Entity<Part>().Property(p => p.UnitCost).HasPrecision(18, 2);
            modelBuilder.Entity<MaintenanceSchedule>().Property(ms => ms.EstimatedCost).HasPrecision(18, 2);

            // Asset relationships
            modelBuilder.Entity<Asset>()
                .HasOne(a => a.Department)
                .WithMany(d => d.Assets)
                .HasForeignKey(a => a.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // User relationships
            modelBuilder.Entity<User>()
                .HasOne(u => u.Department)
                .WithMany(d => d.Users)
                .HasForeignKey(u => u.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // MaintenanceRequest relationships
            modelBuilder.Entity<MaintenanceRequest>()
                .HasOne(mr => mr.Asset)
                .WithMany(a => a.MaintenanceRequests)
                .HasForeignKey(mr => mr.AssetId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MaintenanceRequest>()
                .HasOne(mr => mr.AssignedToUser)
                .WithMany(u => u.AssignedRequests)
                .HasForeignKey(mr => mr.AssignedToUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // MaintenanceTask relationships
            modelBuilder.Entity<MaintenanceTask>()
                .HasOne(mt => mt.MaintenanceRequest)
                .WithMany(mr => mr.MaintenanceTasks)
                .HasForeignKey(mt => mt.MaintenanceRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MaintenanceTask>()
                .HasOne(mt => mt.Asset)
                .WithMany(a => a.MaintenanceTasks)
                .HasForeignKey(mt => mt.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            // MaintenanceSchedule relationships
            modelBuilder.Entity<MaintenanceSchedule>()
                .HasOne(ms => ms.Asset)
                .WithMany()
                .HasForeignKey(ms => ms.AssetId)
                .OnDelete(DeleteBehavior.Cascade);

            // PartInventory relationships
            modelBuilder.Entity<PartInventory>()
                .HasOne(pi => pi.Part)
                .WithMany(p => p.InventoryHistory)
                .HasForeignKey(pi => pi.PartId)
                .OnDelete(DeleteBehavior.Cascade);

            // AssetHistory relationships
            modelBuilder.Entity<AssetHistory>()
                .HasOne(ah => ah.Asset)
                .WithMany()
                .HasForeignKey(ah => ah.AssetId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
