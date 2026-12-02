using Cars.Core.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cars.Core.Persistence;

/// <summary>
/// EF Core database context for storing the Cars World.
/// Defines database tables and their relationships.
/// </summary>
public class WorldDbContext : DbContext
{
    /// <summary>
    /// Creates the database context using configured options.
    /// </summary>
    public WorldDbContext(DbContextOptions<WorldDbContext> options)
        : base(options)
    {
    }

    // Table containing all car types.
    public DbSet<CarRecord> Cars => Set<CarRecord>();

    // Table containing car groups.
    public DbSet<CarGroupRecord> CarGroups => Set<CarGroupRecord>();

    // Table connecting cars and groups.
    public DbSet<CarGroupMemberRecord> CarGroupMembers
        => Set<CarGroupMemberRecord>();

    /// <summary>
    /// Configures database tables, inheritance and relationships.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure the base car table and inheritance mapping.
        modelBuilder.Entity<CarRecord>(entity =>
        {
            entity.ToTable("Cars");

            entity.HasKey(car => car.Id);

            entity.Property(car => car.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(car => car.Model)
                .HasMaxLength(100)
                .IsRequired();

            // TPH: all car types share one table.
            entity.HasDiscriminator<string>("CarType")
                .HasValue<RaceCarRecord>("RaceCar")
                .HasValue<TowTruckRecord>("TowTruck")
                .HasValue<PoliceCarRecord>("PoliceCar");
        });

        // Configure the car groups table.
        modelBuilder.Entity<CarGroupRecord>(entity =>
        {
            entity.ToTable("CarGroups");

            entity.HasKey(group => group.Id);

            entity.Property(group => group.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(group => group.Name)
                .IsUnique();
        });

        // Configure the many-to-many relationship.
        modelBuilder.Entity<CarGroupMemberRecord>(entity =>
        {
            entity.ToTable("CarGroupMembers");

            // A car can belong to a group only once.
            entity.HasKey(member => new
            {
                member.CarId,
                member.GroupId
            });

            entity.HasOne(member => member.Car)
                .WithMany(car => car.GroupMemberships)
                .HasForeignKey(member => member.CarId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(member => member.Group)
                .WithMany(group => group.CarMemberships)
                .HasForeignKey(member => member.GroupId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}