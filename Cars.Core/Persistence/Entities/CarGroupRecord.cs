using System;
using System.Collections.Generic;
using System.Text;

namespace Cars.Core.Persistence.Entities;

/// <summary>
/// Database entity representing a car group.
/// Stores the group's identity, name and car memberships.
/// </summary>
public class CarGroupRecord
{
    // Unique identifier of the group.
    public Guid Id { get; set; }

    // Display name of the group.
    public string Name { get; set; } = string.Empty;

    // Cars that belong to this group.
    public ICollection<CarGroupMemberRecord> CarMemberships { get; set; }
        = new List<CarGroupMemberRecord>();
}