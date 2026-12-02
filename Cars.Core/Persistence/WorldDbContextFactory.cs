using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Cars.Core.Persistence;

/// <summary>
/// Creates WorldDbContext instances for EF Core design-time operations.
/// Used by migration tools.
/// </summary>
public class WorldDbContextFactory
    : IDesignTimeDbContextFactory<WorldDbContext>
{
    /// <summary>
    /// Creates a database context for migrations.
    /// </summary>
    public WorldDbContext CreateDbContext(string[] args)
    {
        // Use the same LocalDB database as the application.
        string connectionString =
     @"Server=(localdb)\MSSQLLocalDB;Database=CarsWorldEfDb;Trusted_Connection=True;TrustServerCertificate=True;";

        DbContextOptionsBuilder<WorldDbContext> optionsBuilder = new();

        optionsBuilder.UseSqlServer(connectionString);

        return new WorldDbContext(optionsBuilder.Options);
    }
}
