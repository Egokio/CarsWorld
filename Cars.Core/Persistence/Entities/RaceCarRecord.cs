
using System;
using System.Collections.Generic;
using System.Text;

namespace Cars.Core.Persistence.Entities;

/// <summary>
/// Database entity for RaceCar.
/// Inherits common properties from CarRecord.
/// </summary>
public class RaceCarRecord : CarRecord
{
    // Current turbo level of the race car.
    public int TurboLevel { get; set; }
}