using System;
using System.Collections.Generic;
using System.Text;


using Cars.Core;
using Cars.Core.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cars.WpfApp.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWorldStorage(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Read the connection string for ADO.NET.
        string connectionString =
            configuration.GetConnectionString("DatabaseConnection")
            ?? throw new InvalidOperationException(
                "Database connection string was not found.");

        // Read the connection string for EF Core.
        string efConnectionString =
            configuration.GetConnectionString("EfDatabaseConnection")
            ?? throw new InvalidOperationException(
                "EF Core database connection string was not found.");

        // Register the ADO.NET connection.
        services.AddSingleton(
            new DatabaseConnection(connectionString));

        // Register the EF Core database context.
        services.AddDbContext<WorldDbContext>(options =>
            options.UseSqlServer(efConnectionString));

        // Register the selected storage implementation.
        services.AddScoped<IWorldStorage>(provider =>
        {
            string storageType =
                configuration["Storage:Type"] ?? "ADO.NET";

            return storageType.ToUpperInvariant() switch
            {
                "JSON" => new JsonWorldStorage(),
                "XML" => new XmlWorldStorage(),

                "SQL" or "ADO.NET" =>
                    new SqlWorldStorage(
                        provider.GetRequiredService<DatabaseConnection>()),

                "EF" =>
                    new EfWorldStorage(
                        provider.GetRequiredService<WorldDbContext>()),

                _ => throw new InvalidOperationException(
                    $"Unknown storage type: {storageType}")
            };
        });

        return services;
    }
}
