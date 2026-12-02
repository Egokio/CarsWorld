
using System;
using System.Collections.Generic;
using System.Text;

namespace Cars.Core.Persistence.Entities;

/// <summary>
/// Database entity for TowTruck.
/// Inherits common properties from CarRecord.
/// </summary>
public class TowTruckRecord : CarRecord
{
    // Maximum weight the tow truck can carry.
    public int TowCapacity { get; set; }
}