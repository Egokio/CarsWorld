using System;
using System.Collections.Generic;

namespace Cars.Core.Persistence.Entities;

/// <summary>
/// Database entity representing membership of a car in a group.
/// Connects CarRecord and CarGroupRecord.
/// </summary>
public class CarGroupMemberRecord
{
    // Foreign key to the car.
    public Guid CarId { get; set; }

    // Navigation property to the car.
    public CarRecord Car { get; set; } = null!;

    // Foreign key to the group.
    public Guid GroupId { get; set; }

    // Navigation property to the group.
    public CarGroupRecord Group { get; set; } = null!;
}