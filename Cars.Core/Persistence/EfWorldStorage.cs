using Cars.Core.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cars.Core.Persistence;

/// <summary>
/// Stores and restores the Cars World using Entity Framework Core.
/// Implements the existing IWorldStorage contract.
/// </summary>
public class EfWorldStorage : IWorldStorage
{

    public bool RequiresFilePath => false;

    private readonly WorldDbContext dbContext;

    /// <summary>
    /// Creates the EF Core storage using the database context.
    /// </summary>
    public EfWorldStorage(WorldDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    /// <summary>
    /// Saves the complete world to the database in one transaction.
    /// </summary>
    public async Task SaveAsync(
        WorldDto world,
        string path,
        CancellationToken token = default)
    {
        ArgumentNullException.ThrowIfNull(world);

        // Validate the world before changing database contents.
        WorldValidator.Validate(world);

        // Start a transaction to guarantee atomic saving.
        await using var transaction =
            await dbContext.Database.BeginTransactionAsync(token);

        // Remove old group memberships first.
        dbContext.CarGroupMembers.RemoveRange(
            await dbContext.CarGroupMembers.ToListAsync(token));

        // Remove old cars and groups.
        dbContext.Cars.RemoveRange(
            await dbContext.Cars.ToListAsync(token));

        dbContext.CarGroups.RemoveRange(
            await dbContext.CarGroups.ToListAsync(token));

        // Save deletions before inserting the new world.
        await dbContext.SaveChangesAsync(token);

        // Convert DTO cars into EF Core entities.
        List<CarRecord> carRecords = world.Cars
            .Select(CreateCarRecord)
            .ToList();

        // Convert DTO groups into EF Core entities.
        List<CarGroupRecord> groupRecords = world.Groups
            .Select(group => new CarGroupRecord
            {
                Id = group.Id,
                Name = group.Name
            })
            .ToList();

        // Create records connecting cars and groups.
        List<CarGroupMemberRecord> memberships = world.Groups
            .SelectMany(group => group.CarIds.Select(carId =>
                new CarGroupMemberRecord
                {
                    CarId = carId,
                    GroupId = group.Id
                }))
            .ToList();

        // Add all new records to the database context.
        dbContext.Cars.AddRange(carRecords);
        dbContext.CarGroups.AddRange(groupRecords);
        dbContext.CarGroupMembers.AddRange(memberships);

        // Save the complete world.
        await dbContext.SaveChangesAsync(token);

        // Confirm the transaction.
        await transaction.CommitAsync(token);
    }


    /// <summary>
    /// Converts a car DTO into the corresponding EF Core entity.
    /// </summary>
    private static CarRecord CreateCarRecord(CarDto car)
    {
        return car.Type switch
        {
            "RaceCar" => new RaceCarRecord
            {
                Id = car.Id,
                Name = car.Name,
                Model = car.Model,
                Speed = car.Speed,
                Fuel = car.Fuel,
                Condition = car.Condition,
                ReactionCount = car.ReactionCount,
                TurboLevel = car.TurboLevel
                    ?? throw new InvalidOperationException(
                        "RaceCar TurboLevel is missing.")
            },

            "TowTruck" => new TowTruckRecord
            {
                Id = car.Id,
                Name = car.Name,
                Model = car.Model,
                Speed = car.Speed,
                Fuel = car.Fuel,
                Condition = car.Condition,
                ReactionCount = car.ReactionCount,
                TowCapacity = car.TowCapacity
                    ?? throw new InvalidOperationException(
                        "TowTruck TowCapacity is missing.")
            },

            "PoliceCar" => new PoliceCarRecord
            {
                Id = car.Id,
                Name = car.Name,
                Model = car.Model,
                Speed = car.Speed,
                Fuel = car.Fuel,
                Condition = car.Condition,
                ReactionCount = car.ReactionCount,
                SirenOn = car.SirenOn
                    ?? throw new InvalidOperationException(
                        "PoliceCar SirenOn is missing.")
            },

            _ => throw new InvalidOperationException(
                $"Unknown car type: {car.Type}")
        };
    }


    /// <summary>
    /// Converts an EF Core car entity into a car DTO.
    /// </summary>
    private static CarDto CreateCarDto(CarRecord car)
    {
        return car switch
        {
            RaceCarRecord raceCar => new CarDto
            {
                Id = raceCar.Id,
                Type = "RaceCar",
                Name = raceCar.Name,
                Model = raceCar.Model,
                Speed = raceCar.Speed,
                Fuel = raceCar.Fuel,
                Condition = raceCar.Condition,
                ReactionCount = raceCar.ReactionCount,
                TurboLevel = raceCar.TurboLevel
            },

            TowTruckRecord towTruck => new CarDto
            {
                Id = towTruck.Id,
                Type = "TowTruck",
                Name = towTruck.Name,
                Model = towTruck.Model,
                Speed = towTruck.Speed,
                Fuel = towTruck.Fuel,
                Condition = towTruck.Condition,
                ReactionCount = towTruck.ReactionCount,
                TowCapacity = towTruck.TowCapacity
            },

            PoliceCarRecord policeCar => new CarDto
            {
                Id = policeCar.Id,
                Type = "PoliceCar",
                Name = policeCar.Name,
                Model = policeCar.Model,
                Speed = policeCar.Speed,
                Fuel = policeCar.Fuel,
                Condition = policeCar.Condition,
                ReactionCount = policeCar.ReactionCount,
                SirenOn = policeCar.SirenOn
            },

            _ => throw new InvalidOperationException(
                $"Unknown car entity type: {car.GetType().Name}")
        };
    }


    /// <summary>
    /// Loads the complete world from the database.
    /// Restores concrete car types and group memberships.
    /// </summary>
    public async Task<WorldDto> LoadAsync(
        string path,
        CancellationToken token = default)
    {
        // Load all cars. EF Core uses the discriminator
        // to restore the correct derived entity types.
        List<CarRecord> carRecords = await dbContext.Cars
            .AsNoTracking()
            .ToListAsync(token);

        // Load groups together with their memberships.
        List<CarGroupRecord> groupRecords = await dbContext.CarGroups
            .Include(group => group.CarMemberships)
            .AsNoTracking()
            .ToListAsync(token);

        // Convert database entities into DTO objects.
        WorldDto world = new()
        {
            Cars = carRecords
                .Select(CreateCarDto)
                .ToList(),

            Groups = groupRecords
                .Select(group => new CarGroupDto
                {
                    Id = group.Id,
                    Name = group.Name,
                    CarIds = group.CarMemberships
                        .Select(member => member.CarId)
                        .ToList()
                })
                .ToList()
        };

        // Validate the restored world before returning it.
        WorldValidator.Validate(world);

        return world;
    }
}