using System;
using System.Collections.Generic;
using System.Text;

namespace Cars.Core.Persistence.Entities;

/// <summary>
/// Database entity for PoliceCar.
/// Inherits common properties from CarRecord.
/// </summary>
public class PoliceCarRecord : CarRecord
{
    // Indicates whether the police siren is currently enabled.
    public bool SirenOn { get; set; }
}