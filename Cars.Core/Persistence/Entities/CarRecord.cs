using System;
using System.Collections.Generic;

namespace Cars.Core.Persistence.Entities;

/// <summary>
/// Base database entity for all car types.
/// Contains properties shared by every car.
/// </summary>
public abstract class CarRecord
{
    // Unique car identifier.
    public Guid Id { get; set; }

    // Basic car information.
    public string Name { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;

    // Current car state.
    public int Speed { get; set; }
    public int Fuel { get; set; }
    public int Condition { get; set; }

    // Number of reactions received by this car.
    public int ReactionCount { get; set; }

    // Groups to which this car belongs.
    public ICollection<CarGroupMemberRecord> GroupMemberships { get; set; }
        = new List<CarGroupMemberRecord>();
}