using System;
using System.Collections.Generic;
using System.Text;




namespace Cars.Core;

// Represents a car identity as an immutable value object.
public readonly record struct CarId
{
    public Guid Value { get; }

    public CarId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("Car ID cannot be empty.");

        Value = value;
    }
}
